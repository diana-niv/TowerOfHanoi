# Report

**Course:** C# Development SS2026 (4 ECTS, 3 SWS)
**Student ID:** CC241007
**BCC Group:** Group C
**Name:** Diana Ivanova

---

## Methodology

The Tower of Hanoi puzzle has two rules: you can only move one disk at a time, and you can never place a larger disk on top of a smaller one. The goal is to move the entire stack from the left peg to the right peg.

### Recursive Solution

The recursive approach is based on a simple observation: to move a stack of n disks from peg A to peg C, you always need to do the same three things:

1. Move the top n-1 disks out of the way onto peg B
2. Move the bottom (largest) disk directly to peg C
3. Move the n-1 disks from peg B onto peg C

The function calls itself twice with n-1 each time, and keeps doing that until it reaches 0 disks. The whole thing then unwinds back up and the moves happen in the right order.

### Iterative Solution

The iterative solution does the same thing but using a loop and an explicit `Stack<T>` instead of recursion. The stack holds pending tasks - each task is a tuple of four values: how many disks to move, which peg to move from, which peg to move to, and which peg to use as a helper.

The loop keeps running as long as there are tasks left. If a task has only 1 disk, it gets executed immediately. If it has more than 1 disk, it gets broken down into 3 smaller tasks which are pushed back onto the stack in reverse order (because the stack is last-in first-out, the first task to run needs to be pushed last).

Both solutions produce the exact same sequence of moves.

### ASCII Visualization

After every move, `AsciiArtViz` is called to draw the current state of all three pegs. Since `Stack<T>` doesn't support reading by position, each peg is first copied into a regular array and reversed (so index 0 is the bottom). Then the function draws the pegs row by row from the top slot down, using stars to represent disks. Empty slots are just blank space. The peg labels (L), (M), (R) are printed at the bottom.

---

## Additional Features

No additional features were implemented beyond the stated requirements.

---

## Discussion / Conclusion

Understanding the strategy of solving the Tower of Hanoi was difficult in the beginning, but after I watched videos and read more about it online the strategy for solving it made sense. Recursion was very easy to implement as a solving strategy through code, but implementing the iteration strategy was challenging for me. After understanding how to separate the algorithm into "tasks" it became easier to understand.

---

## Work with

This assignment was completed individually.

---

## References

- Tower of Hanoi – Wikipedia: https://en.wikipedia.org/wiki/Tower_of_Hanoi
- Tower of Hanoi interactive example – MathIsFun: https://www.mathsisfun.com/games/towerofhanoi.html
- Microsoft .NET Stack documentation: https://learn.microsoft.com/en-us/dotnet/api/system.collections.stack?view=net-10.0
- Microsoft .NET Array documentation: https://learn.microsoft.com/en-us/dotnet/api/system.array?view=net-10.0#