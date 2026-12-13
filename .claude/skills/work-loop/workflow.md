# Workflow

This document gives the flow of the work and the rules for each role. Each role has its own file:

| Role | File |
|---|---|
| Orchestrator: makes the implementation plan, splits the work into lanes, gives tasks, decides | `.claude/skills/work-loop/roles/orchestrator.md` |
| Worker: does one task | `.claude/skills/work-loop/roles/worker.md` |
| Review agent: reviews one pull request | `.claude/skills/work-loop/roles/reviewer.md` |
| Merger: merges a finished lane into the trunk | `.claude/skills/work-loop/roles/merger.md` |

These files name no branch, no path and no command of a project. The orchestrator fixes them at the start of each run ("The setup of a run"). The code guidelines, the gates and the build are in the project documents of that setup.

## Terms

| Term | Meaning |
|---|---|
| Trunk | The branch that gets the pull requests of the run. The orchestrator fixes it with the user at the start of the run |
| Gate document | The project document that gives the gates and their commands |
| Task | One change with one purpose. One task is one pull request into the trunk |
| Lane | The tasks that change the same files, in order. Each task has its own worker. The merger takes a lane as one unit |
| Implementation plan | The plan of a whole run, made before the split and the start. See `.claude/skills/work-loop/roles/orchestrator.md` |
| Round | One piece of work with a scope that is agreed before it starts: a task, the findings of one review, or the failures of one full set |

## The flow of a lane

```text
Orchestrator           Workers               Review agent         Merger
implementation plan
split into lanes
task 1 ──────────────► worker A ─► PR 1 ───► review
task 2 ──────────────► worker B ─► PR 2 ───► review
decide on all ◄──────────────────────────── all findings, one result
decided list ────────► all corrections, one round
                       one reply ──────────► confirm the round
lane ──────────────────────────────────────────────────────────► merge the trunk, resolve
                                                                full set, merge PR 1, PR 2
```

| # | Who | Step |
|---|---|---|
| 1 | Orchestrator | Make the implementation plan on the trunk of that moment. Then split it into lanes and tasks |
| 2 | Orchestrator | Start one worker for each task that can start. A task that needs the task before it starts on the branch of that task, when its pull request is open |
| 3 | Worker | Do the task. Open its pull request. Send the orchestrator its number |
| 4 | Orchestrator | Start one review agent for each pull request, when it opens |
| 5 | Review agent | Give all findings of the pull request to the orchestrator, in one result |
| 6 | Orchestrator | Decide on each finding: accept it, change it or drop it. Send the decided list to the worker, in one message |
| 7 | Worker | Do all decided corrections in one round on the branch. Send one reply |
| 8 | Review agent | Confirm the round, in one result |
| 9 | Orchestrator | When each pull request of a lane has no open finding, give the lane to the merger |
| 10 | Merger | Merge the trunk into the lane and each branch into the next one, resolve the conflicts, run one full set, merge the pull requests in order |

A pull request does not wait for the end of the lane for its review. Its merge waits. A session with no work and no question is free: it costs nothing, and it ends with `STATE: done`.

A conflict with another lane is not resolved during the work. The merger resolves it when the lane is done.

## General rules

- One message for each round. A review sends all its findings in one result. The orchestrator sends its decision on all findings in one message. The worker does all decided corrections, then sends one reply. Nobody sends a finding, a change or a file one by one.
- Each session and each agent uses the model Opus or Haiku. Never use the model Fable for a worker, a merger, a review agent or a subagent.
- A pull request has no CI run. Nobody waits for CI: it runs on the trunk after each merge.
- In a round, do all changes of the scope, then test one time. Do not run a test after each edit, each commit or each push. A commit and a push are free.
- Commit each group of changes that have one purpose. Do not make one commit for each file.
- A merge never uses a rebase.
- Nobody merges into a protected branch of the run. The user does it.
- Do not change a CI file unless the task text names it.
- Never edit a generated file by hand. If a generated file has a merge conflict, take either side, then build again and commit the result. The gate document names the generated files of the project.
- A failure counts as passed only in the cases that the gate document gives.
- No rule exists outside this repository.

## The state line

The last line of each turn of a session is one state line. If two lines apply, use the first of: question, wait, done. A review agent is not a session: it returns its result, with no state line.

```text
STATE: done
STATE: question for user
STATE: question for <session>
STATE: wait for <session>
```

| Line | Meaning |
|---|---|
| `done` | No open action, and no wait. A free session uses this line |
| `question for user` | Only the user can answer. Only the orchestrator uses this line: a worker and the merger send each question to the orchestrator |
| `question for <session>` | A named session must answer |
| `wait for <session>` | A named session has the next action |

## Non-goals

- No full set by a worker. Reason: 3 to 5 full sets at the same time on one machine make each one 2 to 3.5 times slower, and a full set after each round repeats the same tests.
- No conflict resolution during the work. Reason: a later task of a lane often changes the same lines again, and each early merge starts a new test run.
- No local gate script. Reason: a script that is not a gate of the gate document adds its own faults, and they stop work.
- No list of files or lines in a task text. Reason: each error in the list becomes a question or a review finding.
