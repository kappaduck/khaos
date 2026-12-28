---
name: explore
description: Explore an idea or a "what if" about Khaos and end with a verdict, before any design. Use when asked to explore a thought, to find out whether an idea is possible or worth it, or to compare it with what Khaos does today. For an API that is already wanted, use design instead.
argument-hint: <idea>
---

# Exploring an idea for Khaos

The idea is `$ARGUMENTS`. An exploration answers one question, is it worth doing, and "no" is a good answer. The
rules it follows are in `CLAUDE.md` ("Sources", "Other engines", "Fast and light"); this skill is the procedure.

The answer goes in the conversation. Write a file only when asked.

## 1. Read what exists

- The code the idea touches, as it is today. Say what it really does, with links to the lines, since an idea often
  starts from a guess about it.
- The decisions that touch it, in `docs/design/` and `docs/guides/roadmap.md`. When the idea was already settled or
  noted, say where and why, then what is new this time.

## 2. Name the problem

Say in one or two sentences what the idea would make better, and for whom ("Who Khaos is for" in `CLAUDE.md`). When
the idea is a solution without a problem, say so, then look for the problem it could solve.

Ask a question only when two readings of the idea lead to different explorations.

## 3. Prove it

- Look every fact up, never from memory, with the Context7 ids of the Sources table in `CLAUDE.md`.
- Measure what can be measured (time, allocations, size) and try what can fail (a missing service, a wrong name).
  Compare with what Khaos does today, not with nothing.
- A probe is small, throwaway and outside the repository. A build, a benchmark or a trace of Khaos itself asks first.
- Give the conditions with the numbers (JIT or NativeAOT, the platform, how many runs), and say what was not tested.
  A difference smaller than the noise is no difference.

## 4. Compare

- Two or three forms the idea can take, each with the few lines a game would write, what it gives and what it costs.
  Doing nothing is always one of them.
- How other engines answer the same problem, with links, when it helps the verdict.
- The platforms of `CLAUDE.md`. An idea that fails in the browser or under NativeAOT says so first.

## 5. Give the verdict

Start the answer with it, then the reasons. One of these:

- **Keep what exists**, with what would change the answer.
- **Later**, with what has to come first and where to note it.
- **Design it**, with the question the design must settle. The `design` skill takes over once the maintainer agrees.

Name the part of the idea that is worth keeping even when the rest is not.
