# Tower of Hanoi

A C# console application that solves the Tower of Hanoi puzzle two different ways: recursively and iteratively. After every single move, the current state of the puzzle is drawn in the console using ASCII art so you can follow along step by step.

---

## About The Project

This was made as Assignment 1 for the C-Sharp Development course as C# console application that solves the Tower of Hanoi puzzle.

**Built with:**
- Language: C#
- Runtime: .NET 10
- IDE: Visual Studio Code
---

## Getting Started

### Prerequisites

You need the .NET 10 SDK installed.

To check if it's already installed, open a terminal and run:
```bash
dotnet --version
```
The version number should start with `10.`

---

### Installation

1. Unzip the project folder
2. Open a terminal and navigate into the `hanoi` folder:
```bash
cd path/to/Assignment1_CC241007_Diana_Ivanova/hanoi
```

---

### Usage

Run the program with `dotnet run`, followed by the strategy and the number of disks:

**Recursive:**
```bash
dotnet run -Recursive 4
```

**Iterative:**
```bash
dotnet run -Iterative 4
```

You can swap out `4` for any positive whole number.

---

## Roadmap

### What's implemented
-  Recursive solution
- Iterative solution using `Stack<T>`
- ASCII art visualization after every move
- Move log printed above each state: `Disk X moved from (L) to (R)`
- Final move count compared against the optimal number
- Input validation with usage instructions on bad input
- Animation delay for disk counts of 6 or fewer

---

## Contributing

This is a university assignment so it's not open for contributions. Feel free to fork it and play around with it :)

---

## License

This project doesn't have license.

---

## Contact

**Name:** Diana Ivanova
**Email:** cc241007@ustp-students.at

---

## Acknowledgements

- Tower of Hanoi – Wikipedia: https://en.wikipedia.org/wiki/Tower_of_Hanoi
- Tower of Hanoi interactive example – MathIsFun: https://www.mathsisfun.com/games/towerofhanoi.html
- Microsoft .NET Stack documentation: https://learn.microsoft.com/en-us/dotnet/api/system.collections.stack?view=net-10.0