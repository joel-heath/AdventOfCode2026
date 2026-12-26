# Advent of Code 2026
My C# solutions to [Advent of Code 2026](https://adventofcode.com/2026).

## Set-up
If you'd like to run my solutions on your input, you can clone this repo, and either manually create the file `Inputs/Day{n}.txt`, or alternatively you can run `dotnet user-secrets set SessionToken your-aoc-session-token`, and your input will be fetched automatically.

This project is using `.NET 11.0`.

## Notes
Here you can easily navigate each days code and read about how well I think I did.

### Legend
⚫ Unsolved, probably cuz im lowkey drowning in uni work 😔✌️✌️ (slowed + reverb)

#### Purely functional solutions
🟣 The quintessential one-liner. \
🟢 Functions are allowed: 1. base cases 2. variable initialisations 3. return line. \
🟡 Fully functional solution that is a bit all-over-the-place.

#### Multi-paradigm solutions
🟪 The quintessential multi-paradigm solution. Clear reduced code that is functional where possible with simplified iterative parts. \
🟩 Short, succinct code \
🟨 Unreduced code, but not largely inefficient. \
🟥 A poorer solution than most out there. (Brute forces when there's no need, hard-coded to my input etc.)

| **Day** | **Verbosity** | **Notes** |
|:---:|:---:|:---:|
| [1](AdventOfCode2026/Day01.cs) | 🟣 | Actually the first time I learnt about `.CountBy()`, as in this instance creating `IGrouping`s is unnecessary and can be skipped! Really missing partial function application because why the actual sigma do I have to write `.Aggregate((acc, x) => acc * x)` instead of some `.Aggregate((*))` 😭 |
| [2](AdventOfCode2026/Day02.cs) | 🟢 | the most trouble a day 2 has ever given me 😭 I got to use `.CountBy()` AGAIN I'm becoming a count by expert. My approach was to bruteforce the highest distance of a just the unique colours with no repeats, then add in full-length cycles for each colour repeat. lowk a greedy algorithm would've worked fine but oh well. |
| [3](AdventOfCode2026/Day03.cs) | 🟢 | Today's gave me a chance to improve the efficiency of my Combinatorics class (which I made while taking a Maths module two years ago, and no longer remember how any of it works. Copilot was keen to have a hand in it and now I REALLY don't understand why any of it works. |
| [4](AdventOfCode2026/Day04.cs) | 🟩 | I got a chance to use C# 15's new labeled break and continue which is so nice to have. I tried probably 3 wholly different approaches including Regexes and was considering some sort of state-space search but thankfully the right approach finally clicked: consider every prefix of the barcode, then greedily assign values to the illegible colours, it's actually pretty simple! |
| [5](AdventOfCode2026/Day05.cs) | 🟩 | I got ANOTHER chance to use niche modern C# features, this time list patterns within a switch expression from C# 11, reminds me of how we used to pattern match over linked lists in Haskell. |
| [6](AdventOfCode2026/Day06.cs) | 🟨 | Really not the cleanest code but I do believe the 'correct' method. My approach was to begin at a corner, crawl around the sides, then fill in the middle left-to-right. For Part 2 I just rotated and transposed until lights 2 and 3 lined up, there's definitely a smarter Mathsy solution. |
| [7](AdventOfCode2026/Day07.cs) | 🟥 | I had to import Google's LP Solver OR-Tools, one of these days I will code my own Simplex implementation and wont need to keep relying on libraries. I'm sure there is a clever problem-specific solution that doesn't rely on LP Solvers but I can't figure it out :) |
| [8](AdventOfCode2026/Day08.cs) | 🟩 | After hours of misery I solved the formula. We take the formula for the Nth triangle number, invert it and floor it to get the step from the index, find the index of the start of that step, find the offset within that step, then recurse. If you think that explanation was confusing think how much harder it was to figure out. |
| [9](AdventOfCode2026/Day09.cs) | 🟨 | The code isnt clean however the appraoch definitely is! I was stuck for ideas on optimisation when I saw someone clever mention Union Finds. We learnt about them in second year, finally UoS did something useful 🥹 By tracking which cells are connected to which others you can deduce the whole map with no backtracking!  |
| [10](AdventOfCode2026/Day10.cs) | 🟨 | Spent ages trying different approaches with different optimisations, the secret was to perform Dijkstra's from each shelter to build a distance map from each point to the shelter, then use that as the heuristic in A* (I had been using a Manhatten distance 💀). |
| [11](AdventOfCode2026/Day11.cs) | 🟨 | My approach was to solve backwars starting with the range (2026, 2026). At each step we calculate what ranges would produce the output ranges, and we combine ranges (notably combining (start, mid) and (mid + 1, end) into (start, end)!) then at the end count how many numbers the ranges span. |
| [12](AdventOfCode2026/Day12.cs) | 🟨 | THIS TOOK CENTURIES TO GET the appraoch that finally clicked for me was dynamic programming - seeing solving a mundane's shortest path to each exit, then abstract one recursive layer up and solve a shortest path using mundane rooms as the atomic point rather than characters. Simply (NOT SO SIMPLY) recurse and free stars (ABSOLUTELY ANYTHING BUT FREE 💀⚠️☣️☢️☠️) |