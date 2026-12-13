# Code guidelines

These guidelines apply to each change. The review reports a change that goes against them.

## Before you write code

- Look for code that already does it: in the module, in `src/libraries/`, in the kernel. Use it.
- Look at the architecture around the change. In a VSA app, follow its slices, modules and roles (`docs/slice-layout.md`). In the framework, follow the blocks and groups (`docs/framework-layout.md`).
- Prefer a removal to new code. If a removal gives the result, remove.
- Do not write code for a need that no task has now.

## Reuse

- If a piece of logic is reusable, put it in a library in `src/libraries/` (today: `Umpire.Config`, `Umpire.Types`). Do not write a dedicated copy for one caller.
- Use one clear pattern for one kind of problem. Do not add a second way to do a thing that the code already does.

## Encapsulation

- Put each piece of business logic, each API behavior and each configuration in one method or one service. A later change, a cache or a performance fix is then a change in that one place.
- Keep the internals `internal` or `private`. A public API shows only what a user of the API needs.
- A public API changes only when a task says so.

## Direct code

- Encapsulation does not need an abstraction. Do not add an interface, a base class, a factory or a wrapper with only one use.
- Do not add an indirection: a call that only passes its arguments to another call.
- Do not add a validation that no caller needs. Validate at the entry of a public API, not again at each internal step.
- Keep the flow direct: a reader follows a call from the API to the result with no jump through empty layers.

## No code only for a test

- Do not add a constructor, an interface, a member, a flag or an `InternalsVisibleTo` only to make a test possible. Test through the public API.
- Do not keep code only for a test. When a feature goes, its tests go with it.

## Tests

- Test the public API and its outputs: what a user of the system calls and sees. Do not test the internal parts one by one.
- Each test proves one behavior. Its name states that behavior, and the test fails when the behavior is broken.
- Do not write a test only to have a test. A second test of the same behavior is not necessary.
- Add or update a test with each change of a public behavior.
- Write a test only for a behavior. Do not write a test for the architecture of the code.
- The architecture rules are off for now. Do not add coverage for them, and do not correct their gaps. Full coverage of tests and of architecture is not a goal now.
- If a refactor breaks a test, correct it only when a small rename or a small correction is sufficient. If not, delete the test and name it in the pull request text.
- Use the first kind of test in "Choose the kind of a test" of `docs/testing.md` that can show the behavior.

## Form

- Follow the conventions of the surrounding code: names, structure, folders.
- Do not write comments in C# code (`UMP010106`). Put the information in a name: a type, a member, a variable or a test.
- Do not use a tuple. Use a small named record or struct.
- Do not use `global::`.
- Both namespace forms are permitted (block and file-scoped).
- Give a property the name of its type.
- Do not add an empty plumbing class to a consumer app.

## Documents

- A document gives only the current state: no history and no "was removed" notes. History goes into the commit and the pull request text.
- Each fact has one home document. `AGENTS.md` is the index.
