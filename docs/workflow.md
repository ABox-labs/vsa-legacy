# Workflow

This document gives the flow of the work and the rules for each role. Each role has its own file:

| Role | File |
|---|---|
| Orchestrator: plans, splits the work into lanes, gives tasks, decides | `docs/roles/orchestrator.md` |
| Worker: does the tasks of one lane | `docs/roles/worker.md` |
| Review agent: reviews one pull request | `docs/roles/reviewer.md` |
| Merger: merges a finished lane into the trunk | `docs/roles/merger.md` |

The code guidelines are in `docs/code.md`. The gates are in `docs/testing.md`.

## Terms

| Term | Meaning |
|---|---|
| Trunk | The branch `integration/stop-1`. It holds the work that is not in `main` |
| Task | One change with one purpose. One task is one pull request into the trunk |
| Lane | The tasks that change the same files, in order. One worker has one lane |
| Round | One piece of work with a scope that is agreed before it starts: a task, the findings of one review, or the failures of one full set |

## The flow of a lane

```text
Orchestrator           Worker                Review agent         Merger
lane ────────────────► task 1 ─► PR 1 ─────► review
                       task 2 ─► PR 2 ─────► review
decide on all ◄──────────────────────────── all findings, one result
decided list ────────► all corrections, one round
                       one reply ──────────► confirm the round
lane done ◄─────────── lane done
lane ──────────────────────────────────────────────────────────► merge the trunk, resolve
                                                                full set, merge PR 1, PR 2
```

| # | Who | Step |
|---|---|---|
| 1 | Orchestrator | Give the worker a lane: its tasks, in order |
| 2 | Worker | Do task 1. Open its pull request. Start task 2 on the branch of task 1 |
| 3 | Orchestrator | Start one review agent for each pull request, when it opens |
| 4 | Review agent | Give all findings of the pull request to the orchestrator, in one result |
| 5 | Orchestrator | Decide on each finding: accept it, change it or drop it. Send the decided list to the worker, in one message |
| 6 | Worker | Do all decided corrections in one round on the branch. Merge the correction up into the branches above it. Send one reply |
| 7 | Review agent | Confirm the round, in one result |
| 8 | Worker | When each pull request of the lane has no open finding, tell the orchestrator: lane done |
| 9 | Orchestrator | Give the lane to the merger |
| 10 | Merger | Merge the trunk into the lane, resolve the conflicts, run one full set, merge the pull requests in order |

A pull request does not wait for the end of the lane for its review. Its merge waits.

A conflict with another lane is not resolved during the work. The merger resolves it when the lane is done.

## General rules

- One message for each round. A review sends all its findings in one result. The orchestrator sends its decision on all findings in one message. The worker does all decided corrections, then sends one reply. Nobody sends a finding, a change or a file one by one.
- Each session and each agent uses the model Opus or Haiku. Never use the model Fable for a worker, a merger, a review agent or a subagent.
- A pull request has no CI run. Nobody waits for CI: it runs on the trunk after each merge.
- In a round, do all changes of the scope, then test one time. Do not run a test after each edit, each commit or each push. A commit and a push are free.
- Commit each group of changes that have one purpose. Do not make one commit for each file.
- A merge never uses a rebase.
- Never edit a `State/` file by hand. Each pull request holds the `State/` files of its own build. If a `State/` file has a merge conflict, take either side, then build again and commit the result. Run `git config merge.facts-either.driver true` one time in each clone.
- A failure counts as passed only in the cases of "Cause of a failed run" in `docs/testing.md`.
- No rule exists outside this repository.

## The state line

The last line of each turn of a session is one state line. If two lines apply, use the first of: question, wait, done.

```text
STATE: done
STATE: question for user
STATE: question for <session>
STATE: wait for <session>
```

| Line | Meaning |
|---|---|
| `done` | No open action, and no wait |
| `question for user` | Only the user can answer |
| `question for <session>` | A named session must answer |
| `wait for <session>` | A named session has the next action |

## Non-goals

- No full set by a worker. Reason: 3 to 5 full sets at the same time on one machine make each one 2 to 3.5 times slower, and a full set after each round repeats the same tests.
- No conflict resolution during the work. Reason: a later task of a lane often changes the same lines again, and each early merge starts a new test run.
- No local gate script. Reason: a script that is not a gate of `docs/testing.md` adds its own faults, and they stop work.
- No list of files or lines in a task text. Reason: each error in the list becomes a question or a review finding.
