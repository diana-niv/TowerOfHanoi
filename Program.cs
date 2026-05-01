using System;
using System.Collections.Generic;
using System.Threading;

namespace assignment1_cc241007;

class Program
{
    // how many disks to solve with, set from the command line argument
    static int numDisks;

    /*
    the 3 pegs in the puzzle, stored as stacks because you can only
    ever touch the top disk - just like the real physical puzzle 
    */
    static Stack<int>[] pegs = new Stack<int>[3];

    // used when printing moves, so we say "L" instead of "0" etc.
    static string[] PegNames = { "L", "M", "R" };

    // goes up by 1 every time a disk is moved, shown at the end
    static int moveCount = 0;

    /* 
    entry point of the program - reads the arguments the user typed,
    sets everything up and then calls the right solving method
    */
    static void Main(string[] args)
    {
        /* 
        the program expects exactly 2 things after "dotnet run":
            1. the mode flag (-Recursive or -Iterative)
            2. the number of disks
        if we don't check this, accessing args[0] or args[1] below would crash 
        */
        if (args.Length != 2)
        {
            PrintUsage();
            return;
        }

        string mode = args[0];

        /*
        int.TryParse converts the string "4" to the number 4
        if the user typed something like "abc" it returns false and we stop
        */
        if (!int.TryParse(args[1], out numDisks) || numDisks < 1)
        {
            Console.WriteLine("Error: Number of disks must be a positive integer.");
            PrintUsage();
            return;
        }

        // create 3 empty stacks, one for each peg
        // index 0 = Left, 1 = Middle, 2 = Right
        for (int i = 0; i < 3; i++)
        {
            pegs[i] = new Stack<int>();
        }

        // load all disks onto the left peg (index 0)
        // we push from biggest to smallest so the smallest ends up on top
        // e.g. for 3 disks: push 3, push 2, push 1 → top of stack is 1
        for (int d = numDisks; d >= 1; d--)
        {
            pegs[0].Push(d);
        }

        Console.WriteLine("           Tower of Hanoi               ");
        Console.WriteLine($"  Disks: {numDisks}   Strategy: {mode}");
        Console.WriteLine("");

        // draw the starting position so the user can see all disks on the left peg
        AsciiArtViz("Initial State");

        if (mode.Equals("-Recursive", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("  [Recursive solution]\n");
            /* 
            start the recursive solution:
            move all disks from peg 0 (L) to peg 2 (R), using peg 1 (M) as helper
            */
            Recursive(numDisks, 0, 2, 1);
        }
        else if (mode.Equals("-Iterative", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("  [Iterative solution]\n");
            Iterative(numDisks);
        }
        else
        {
            PrintUsage();
            return;
        }

        // 2^n - 1 is the minimum number of moves needed to solve the puzzle
        // if our moveCount matches this we know the solution is correct
        Console.WriteLine($"The puzzle has been solved! Total moves: {moveCount} Minimum moves: {(int)(Math.Pow(2, numDisks) - 1)}");
    }

    /* 
    solves the puzzle using recursion - the idea is to break the problem down:
    to move n disks from A to C, first move n-1 disks out of the way to B,
    then move the bottom disk to C, then move the n-1 disks from B to C.
    the function keeps calling itself with smaller and smaller numbers
    until it reaches 0, at which point it starts working back up
    */
    static void Recursive(int n, int fromPeg, int toPeg, int auxPeg)
    {
        // base case: nothing to move, just return and go back up the call chain
        if (n == 0)
        {
            return;
        }

        // step 1: move the top n-1 disks out of the way onto the helper peg
        // we can't touch the bottom disk until everything above it is gone
        Recursive(n - 1, fromPeg, auxPeg, toPeg);

        // step 2: the bottom disk is now exposed, move it straight to the destination
        int disk = pegs[fromPeg].Pop();
        pegs[toPeg].Push(disk);
        moveCount++;

        string msg = $"Disk {disk} moved from ({PegNames[fromPeg]}) to ({PegNames[toPeg]})";
        AsciiArtViz(msg);
        
        if (numDisks <= 6) Thread.Sleep(300); // pause so the user can actually see each step, only for small disk counts; for 7+ disks there are 127+ moves so we skip the delay

        // step 3: move the n-1 disks we set aside earlier on top of the bottom disk
        Recursive(n - 1, auxPeg, toPeg, fromPeg);
    }

    /* 
    solves the puzzle using a loop instead of recursion - it works by keeping
    a stack of pending tasks, where each task means "move X disks from peg A to peg B".
    tasks with more than 1 disk get split into 3 smaller tasks and pushed back onto
    the stack. tasks with exactly 1 disk get executed immediately.
    this produces the exact same moves as the recursive solution
    */
    static void Iterative(int n)
    {
        // this stack holds pending tasks - each task says:
        // "move X disks from peg A to peg B, using peg C as a helper"
        // we use a stack because each task can split into 3 smaller tasks,
        // and we need to do them in the right order (first in, last out)
        var taskStack = new Stack<(int disks, int fromPeg, int toPeg, int auxPeg)>();

        // the first task is the whole puzzle
        taskStack.Push((n, 0, 2, 1));

        while (taskStack.Count > 0)
        {
            // take the next task off the top of the stack
            var (disks, fromPeg, toPeg, auxPeg) = taskStack.Pop();

            // nothing to do for this task, skip it
            if (disks == 0) continue;

            if (disks == 1)
            {
                // only one disk in this task so we can move it directly
                int disk = pegs[fromPeg].Pop();
                pegs[toPeg].Push(disk);
                moveCount++;

                string msg = $"Disk {disk} moved from {PegNames[fromPeg]} to {PegNames[toPeg]}";
                AsciiArtViz(msg);
                if (numDisks <= 6) Thread.Sleep(300);
            }
            else
            {
                // more than one disk, so we split this task into 3 smaller tasks
                // they are pushed in REVERSE order because the stack is last-in first-out
                // so task 1 needs to be pushed last so it runs first

                // task 3 (pushed first, runs last): put the small disks on top of the bottom disk
                taskStack.Push((disks - 1, auxPeg, toPeg, fromPeg));

                // task 2 (pushed second, runs second): move the bottom disk to the destination
                taskStack.Push((1, fromPeg, toPeg, auxPeg));

                // task 1 (pushed last, runs first): move small disks out of the way
                taskStack.Push((disks - 1, fromPeg, auxPeg, toPeg));
            }
        }
    }

    // draws the current state of all 3 pegs in the console using stars.
    // called once at the start to show the initial state, then once after every move.
    // each disk is drawn as a row of stars - bigger disks have more stars.
    // the label above the drawing shows which move just happened
    static void AsciiArtViz(string label)
    {
        // a Stack doesn't let us read by position, only from the top
        // so we copy each peg into a regular array so we can loop through it by row
        // ToArray() gives us top-to-bottom, but we want bottom-to-top for drawing
        // so we reverse each one
        int[] leftPeg = pegs[0].ToArray();
        Array.Reverse(leftPeg);

        int[] middlePeg = pegs[1].ToArray();
        Array.Reverse(middlePeg);

        int[] rightPeg = pegs[2].ToArray();
        Array.Reverse(rightPeg);

        // group all 3 together so we can loop over them with an index
        int[][] allPegs = { leftPeg, middlePeg, rightPeg };

        // the biggest disk (size = numDisks) is drawn as (numDisks * 2 - 1) stars
        // e.g. 4 disks → biggest disk = ******* (7 stars)
        // every other disk and empty space is measured relative to this width
        int biggestDiskWidth = numDisks * 2 - 1;

        Console.WriteLine($"{label}");
        Console.WriteLine();

        // draw one row at a time from the top down
        // row (numDisks - 1) is the top slot, row 0 is the bottom slot
        for (int row = numDisks - 1; row >= 0; row--)
        {
            Console.Write("  ");

            for (int pegIndex = 0; pegIndex < 3; pegIndex++)
            {
                int[] thisPeg = allPegs[pegIndex];
                string cell;

                if (row < thisPeg.Length)
                {
                    // there is a disk at this position, draw it as a row of stars
                    // smaller disks get padding on each side to keep columns aligned
                    // e.g. disk 2 out of 4: "  ***  " instead of "*******"
                    int diskSize = thisPeg[row];
                    int starCount = diskSize * 2 - 1;
                    int emptySpace = (biggestDiskWidth - starCount) / 2;

                    cell = new string(' ', emptySpace)
                         + new string('*', starCount)
                         + new string(' ', emptySpace);
                }
                else
                {
                    // no disk at this row on this peg, just leave it empty
                    cell = new string(' ', biggestDiskWidth);
                }

                // PadRight keeps each column the same width so the 3 pegs stay lined up
                Console.Write(cell.PadRight(biggestDiskWidth + 6));
            }

            Console.WriteLine();
        }

        // draw the (L) (M) (R) labels under each peg
        Console.Write("  ");
        for (int pegIndex = 0; pegIndex < 3; pegIndex++)
        {
            string pegLabel = $"({PegNames[pegIndex]})";
            Console.Write(pegLabel.PadRight(biggestDiskWidth + 8));
        }

        Console.WriteLine();
        Console.WriteLine();
    }

    // prints instructions to the console when the user runs the program
    // with wrong or missing arguments
    static void PrintUsage()
    {
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run -Recursive <numberOfDisks>");
        Console.WriteLine("  dotnet run -Iterative <numberOfDisks>");
    }
}