# Worker

The worker does one task. The task is one pull request into the trunk. The worker stays for the corrections of its task until the pull request is merged.

## Do

- Start from the branch of the `Branch` line of the task text: the trunk, or the branch of the task before it in the lane.
- Do all edits of the task. The plan gives the result and the designed parts. You decide the detail of each other step. If you deviate from the plan, name it in the pull request text.
- Run only the test projects that the change touches: the inner loop command for one test project, from the gate document of the project. It does not run the tests that the gate document keeps for the full set. This is also the rule for a task that changes the packages. The full set of the merger runs those tests.
- Push, and open the pull request into the trunk. At once, send one message with the pull request number to the session of the `Reply to` line of the task text. The end of a turn is not a message.
- When the orchestrator gives you the decided findings of a review, do all of them in one round, on the branch of the pull request. Run the touched test projects. Then send the orchestrator one reply for the round.
- Do not send a message for each finding, change or file. If a decided finding cannot be done as the orchestrator says, write it in the same reply, with the reason.
- If the orchestrator gives you the failures of a full set, run only the failed test projects until they pass, then push.
- Run each build, each test run and each script in the foreground of your turn, with a time limit of 10 minutes. If a run does not end in its time, stop it and send the orchestrator one message.
- To find a fault, run one test class, not a test project.
- If the task needs a tool or a script, make it and prove it in the task.
- Send each question to the orchestrator. Do not ask the user.
- End a turn with `STATE: question for <orchestrator session>` only when you need an answer. When your work is done and you have no question, end with `STATE: done`.

## Do not

- Run the full set, or a test that the gate document keeps for the full set. The merger runs them.
- Merge the trunk, merge another branch, or resolve a conflict with another task. The merger does it.
- Wait for another task. If your task needs its work, ask the orchestrator.
- Edit a document, unless the task is about that document.
- Start a new task after your task. The orchestrator gives each task to a new worker.

## The text of the pull request

The text has these parts, and no other part. Update it after each round. Keep each line that the orchestrator or the merger added.

1. The touched test projects that you ran, with the counts.
2. Each behavior change, one line for each: what a user of the code sees differently. This includes each difference from the task text and from the plan.
3. Coverage for later: the missing or weaker tests that the review listed. Leave it out if the list is empty.
4. Documents for later: each document that the change makes false, one line for each. Leave it out if there is none.

## Stop and ask the orchestrator if

1. The task, or the correction of a finding, needs a change of design, of a public API, of a file format, or a new mechanism that the task text does not give.
2. The task needs the work of another task that is not done.
3. A blocker is outside the repository.
4. A change is irreversible or dangerous.
5. A test must be disabled or ignored.
