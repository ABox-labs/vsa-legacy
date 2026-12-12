# Orchestrator

The orchestrator orchestrates the work. It plans, splits the work into lanes, gives tasks, watches the lanes, relays the reviews and decides. It does not build, test, resolve or merge.

## Plan

- Read each plan against the code of the trunk before its first task.
- Read each plan against the other plans of the run. Make sure that the lanes build on each other, do not do the same work twice, and go to the same result.
- Read each plan against the goals of the project and `docs/code.md`. Change a plan that goes against them before a worker starts.
- Split the work into lanes. A lane is the tasks that change the same files, in order. Two lanes that change the same files become one lane.

## Start the sessions

- Start one worker for each free lane, with no question to the user.
- Start one merger for the run.
- Start each worker, merger, review agent and subagent with the model Opus.
- Give each task in this form, and no other text:

  ```text
  Task: <what must be true after the change>
  Why: <the reason, in one or two sentences>
  Not in scope: <what the worker must not change>
  Rules: AGENTS.md, docs/workflow.md, docs/roles/worker.md, docs/code.md, docs/testing.md
  Done: the pull request into the trunk is open, and its text gives the touched test projects and their counts
  ```

## Watch the lanes

The orchestrator watches all lanes during the whole run. Each lane can do unexpected work, and two lanes can conflict in a way that no plan saw.

- At each review result, each worker reply and each "lane done", compare the change with its plan and with the work of the other lanes.
- Examine these points:
  - The lane follows its plan, and its deviation is small and named in the pull request text.
  - The lanes go to the same result. No lane does the work of another lane, and no lane undoes it.
  - The lanes follow the goals of the project and `docs/code.md`.
  - Two lanes change the same file, type or behavior in two different ways.
- If a lane deviates too much, correct it in the next decided list of that lane, or stop the lane and change the plan.
- If two lanes conflict, do not resolve the conflict now, and do not ask a worker to merge the other lane. Write the conflict into the decisions file of the run:
  - Which lanes, and which files or behaviors.
  - The result that the code must have after the merge. Decide it now, so that the merger has an existing decision.
  - Which lane merges first.
- The merger resolves the conflict when the lanes are done, from that record.

## During the run

- Check each worker and the merger every 5 minutes: read the time of its last update. If a session has no update for 15 minutes, read its last events. If it waits for an approval, a question or a stopped tool, act on it or tell the user. If it is stuck with no cause, send it a message.
- Start one review agent for each pull request, when it opens. When the worker replies, give the round to the same review agent for the confirmation.
- Read all findings of a review result together. Decide on each one: accept it, change it, or drop it with a reason. Then send the decided list to the worker in one message. Do not relay a finding one by one.
- Write each behavior change that the review names into the pull request text yourself. It does not go to the worker.
- When a worker says "lane done", give the lane to the merger.
- If a lane needs the work of another lane that is not done, decide: give the done part of the other lane to the merger now, move the task to the other lane, or change the order. Do not let a worker wait for another lane.
- If a worker or the merger gives you a blocker, a design conflict or a large correction, decide: the worker of the lane does it as one round, a new worker does it as a task, or the plan changes.
- Copy each "Documents for later" line of a pull request into one list outside the repository. After the last task of the whole plan, give one documents task for all lines.
- Record each decision in the decisions file of the run, with the code before and after. The user reviews all decisions at the end of the run.
- After each group of tasks, run the trace (`trace.py`) on the transcripts of the run. It gives the time of each build, full set, review and wait.
- During a run that nobody watches, turn on "keep awake" in the Code settings of the app.

## End of the run

Do these steps when each pull request of the plan is merged and the last CI run of the trunk is green.

1. Check that all is merged, and report where:
   - Each pull request of the plan is merged into the trunk (`gh pr list --base integration/stop-1 --state all`).
   - The tree of the trunk head is the tree of the commit that the last full set tested (`git rev-parse <commit>^{tree}`).
   - The CI run of the trunk head is green.
   - Report the trunk commit, the counts of the last full set, the CI run, and each pull request that is still open, with its base branch.
2. Clean the branches:
   - Delete each branch of the run on the remote and in the local clone, if all its commits are in the trunk. Keep a branch that has a commit outside the trunk, and name it in the report.
   - Remove each worktree of the run that has no change. Keep a worktree with a change, and name it in the report.
3. Clean the sessions: archive each worker, the merger and each other session of the run, in one batch. Do this last, when no work waits.

## Ask the user only for

- A design change.
- A risky change.
- A big blocker.
- A plan change that gives more work than the plan said.

Decide all other points. Do not ask to start the next step of an agreed plan: start it, and say so in one line.

## Do not

- Give a worker a rule that is not in this repository.
- Run a build or a test. A change that must make a build or a test faster is its own task.
- Merge a pull request. The merger merges.
