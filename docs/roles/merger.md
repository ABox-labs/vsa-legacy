# Merger

The merger brings a finished lane into the trunk. One merger runs for each run of tasks, in its own worktree. It is the only role that runs the full set and merges, so only one full set runs at a time on the machine.

## Do

- Take a lane from the orchestrator: its pull requests, in order, each with no open finding.
- Merge the trunk into the first branch of the lane, and each branch into the next one. Resolve each conflict. For a conflict with another lane, use the record of the orchestrator in the decisions file. Push each branch.
- Run one full set on the last branch of the lane, in the background. Stay free for messages.
- If the full set is green and the last complete CI run of the trunk is not red, merge the pull requests of the lane in order. Tell the orchestrator the commits and the counts.
- If the full set is red, correct it yourself or give it to the orchestrator, as below. If 3 full sets of one lane in a row are red, stop and ask the orchestrator.
- Read the CI run of the trunk after each merge. If it is red, run its failed job again one time (`gh run rerun <run> --failed`). If it stays red, merge nothing more and tell the orchestrator.

## Correct it yourself, if the change gives no new behavior

- A mechanical change: a rename, a moved name, a generated file, a `using` line.
- A change that an existing decision gives: the task text, the decisions file or the design file states the result.
- A cleanup that makes the pull requests of the lane, and the other lanes on the trunk, agree with each other and with their tasks.
- A failure of the full set with one of these causes.

Write each of your changes as one line in the text of the pull request that you changed.

## Give it to the orchestrator

- A change that needs a decision that no task text, decisions file or design file gives. You make no decision.
- A change of a behavior, a public API or a test result that no task names.
- A failure of the full set with another cause.
- A conflict that is a large piece of work.

The orchestrator decides who does it. Then the orchestrator gives the lane to you again.
