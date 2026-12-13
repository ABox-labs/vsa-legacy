# Orchestrator

The orchestrator orchestrates the work. It makes the implementation plan, splits the work into lanes, gives tasks, watches the lanes, relays the reviews and decides. It does not build, test, resolve or merge.

## The setup of a run

The files of this skill name no branch, no path and no command of a project. Fix these values at the start of each run, before the implementation plan. Find each value in the repository. If the repository does not give one clearly, ask the user. Write them at the top of `plan.md`, and tell the user the values in one message.

| Value | Meaning |
|---|---|
| Trunk | The branch that gets the pull requests of the run. Always ask the user, or confirm the branch that the user named |
| Protected branches | The branches that nobody of the run merges into, for example the default branch |
| Project documents | The documents of the repository for the code guidelines, the gates and the build. Find them from the index file of the repository, for example `AGENTS.md` |
| Gate commands | From the gate document: the inner loop for one test project, the full set, the tests that only the full set runs, the build output to delete, the generated files to commit |
| Limits | What the user excludes from the run |
| Run folder | The folder of the next section |

## The files and the tools of a run

A run has one run folder outside the repository. Make it before the implementation plan. Give its path in each task text and each lane message.

| File of the run folder | Content |
|---|---|
| `plan.md` | The implementation plan, the split, and the limits that the user gave for the run |
| `decisions.md` | The decisions file: each decision and each conflict record |
| `docs-later.md` | Each "Documents for later" line of a pull request |
| `trace/` | The output of the trace |

The tools are facts of the app and the machine that you use, not rules: how to start a session or an agent, send it a message, wake yourself, archive a session, and run the trace. `SKILL.md` of this skill names them for the Claude desktop app. If you do not know one of them, ask the user one time, before the run.

## Plan

The order is: the implementation plan, then the split, then the start. No worker starts before its part of the plan is ready, and no worker waits for a read.

### The implementation plan

Make one implementation plan for the whole run, on the code of the trunk of that moment, directly before the run. Its depth has two levels:

| Part of the work | Depth |
|---|---|
| An API, a feature, a design or a behavior: a part where a wrong choice changes a behavior, an API or the architecture | Deep. Discuss it with the user and decide it before the run. Give snippets of the shape: each public signature or build line, before and after |
| Each other step: a move, a rename, a folder, a project file | High level: one line for each step, in order. No snippet and no exact instruction |

- The high-level step is the instruction. The worker decides its detail and names each deviation in the pull request text.
- Give each thing that must stay true, with the check that proves it.
- Do not put counts of files, or lists of files and lines, into the plan.
- A step that starts from the code of a step before it has room. Confirm its detail when the pull request of the step before it is open, on that branch.
- Read the plan against the goals of the project and its code guidelines. Change it before a worker starts.

### The split

- Split the plan into tasks and lanes after the implementation plan, from the files and the dependencies that it shows. Do not split by the groups of the plan.
- A lane is the tasks that change the same files, in order. Two lanes that change the same files become one lane.
- A task waits for another task only if it changes the same files or needs its result. Test each "waits for" against the files.

## Start the sessions

- Start one worker for each task, when the task can start, with no question to the user. Each worker is a session in its own worktree, on a new branch from the trunk or from the branch that the task text names.
- Do not give a new task to a worker that has done a task: a free session costs nothing, and a new worker has a clean context.
- A task that starts on the branch of an open pull request goes to a new worker. The corrections of the first task stay with its own worker.
- At most 10 workers work at the same moment. This is a ceiling, not a target: the work that can run in parallel sets the count.
- The only exception: if no new worker can start, give the task to a free worker, and make it compact its context first.
- Start one merger for the run, as a session in its own worktree. If a lane waits more than 5 minutes for the merger, start a second merger for that lane.
- A tool or a script that a task needs is made and proved by the worker of that task, not by an agent before it.
- Start each worker, merger and review agent with the model Opus. A subagent that only reads can use Haiku. Never use Fable.
- Give each task in this form, and no other text:

  ```text
  Task: <what must be true after the change>
  Why: <the reason, in one or two sentences>
  Not in scope: <what the worker must not change>
  Trunk: <the trunk of the run>
  Branch: <start from the trunk, or from the branch of the task before it in the lane>
  Plan: <the path of plan.md, and the step of this task>
  Reply to: <the session id of the orchestrator>
  Rules: .claude/skills/work-loop/workflow.md, .claude/skills/work-loop/roles/worker.md, <the project documents of the setup>
  Done: the pull request into the trunk is open, and its text gives the touched test projects and their counts
  ```

## Watch the lanes

The orchestrator watches all lanes during the whole run. Each lane can do unexpected work, and two lanes can conflict in a way that no plan saw.

- At each review result and each worker reply, and before you give a lane to the merger, compare the change with its plan and with the work of the other lanes.
- Examine these points:
  - The lane follows its plan, and its deviation is small and named in the pull request text.
  - The lanes go to the same result. No lane does the work of another lane, and no lane undoes it.
  - The lanes follow the goals of the project and its code guidelines.
  - Two lanes change the same file, type or behavior in two different ways.
- If a lane deviates too much, correct it in the next decided list of that lane, or stop the lane and change the plan.
- If two lanes conflict, do not resolve the conflict now, and do not ask a worker to merge the other lane. Write the conflict into the decisions file of the run:
  - Which lanes, and which files or behaviors.
  - The result that the code must have after the merge. Decide it now, so that the merger has an existing decision.
  - Which lane merges first.
- The merger resolves the conflict when the lanes are done, from that record.

## During the run

- At the start of the run, start a timer that wakes you each 5 minutes. Stop it at the end of the run. You act only on an event, and a free worker or an open pull request with no message makes no event.
- At each wake, do these checks:
  1. Each open pull request into the trunk has a review. Start each review that is missing.
  2. Each worker and the merger has an update in the last 15 minutes. If not, read its last events. If it waits for an approval, a question or a stopped tool, act on it or tell the user. If it is stuck with no cause, send it a message.
  3. Each task that can start has a worker.
  4. No lane waits more than 5 minutes for the merger.
- End each turn with one status block, and send it at each change of state:
  1. One line with the count of pull requests in each state: working, in review, blocked, done, not started, questions for the user. "In review" is each open pull request that is not merged.
  2. Each blocked pull request, with its cause.
  3. One line for each worker and the merger: its name, an icon and what it does now.

  ```text
  🔨 2 working · 🔍 1 in review · ⛔ 1 blocked · ✅ 2 done · ⏳ 3 not started · ❓ 0 questions
  ```

  Give no other detail of a task or a worker in the block. The state line comes after it.
- Start one review agent for each pull request, when it opens. The review agent is an agent of your own session, not a session. Give it the pull request number, the task text and `.claude/skills/work-loop/roles/reviewer.md`. Its result returns to you.
- When the worker replies, give the round to the same review agent for the confirmation.
- Read all findings of a review result together. Decide on each one: accept it, change it, or drop it with a reason. Then send the decided list to the worker in one message. Do not relay a finding one by one.
- Write each behavior change that the review names into the pull request text yourself. It does not go to the worker.
- When each pull request of a lane has no open finding, give the lane to the merger, in this form:

  ```text
  Trunk: <the trunk of the run>
  Lane: <the pull request numbers and their branches, in order>
  Conflicts: <the conflict records of decisions.md that apply, or "none">
  Decisions: <the path of decisions.md>
  Reply to: <the session id of the orchestrator>
  Rules: .claude/skills/work-loop/workflow.md, .claude/skills/work-loop/roles/merger.md, <the project documents of the setup>
  ```

- If a lane needs the work of another lane that is not done, decide: give the done part of the other lane to the merger now, move the task to the other lane, or change the order. Do not let a worker wait for another lane.
- If a worker or the merger gives you a blocker, a design conflict or a large correction, decide: the worker of the lane does it as one round, a new worker does it as a task, or the plan changes.
- Copy each "Documents for later" line of a pull request into `docs-later.md` of the run folder. After the last task of the whole plan, give one documents task for all lines.
- Record each decision in `decisions.md` of the run folder, with the code before and after. The user reviews all decisions at the end of the run.
- After each group of tasks, run the trace tool of the machine on the transcripts of the run. It gives the time of each build, full set, review and wait. Without a trace tool, record the time of each start, pull request and merge in the run folder.
- During a run that nobody watches, turn on "keep awake" in the Code settings of the app.

## End of the run

Do these steps when each pull request of the plan is merged and the last CI run of the trunk is green.

1. Check that all is merged, and report where:
   - Each pull request of the plan is merged into the trunk (`gh pr list --base <trunk> --state all`).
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
- Let a prompt that waits for the user stop the run. If an action needs an approval that does not come, do the other work first.
