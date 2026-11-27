# Single Server Queueing Model

**Short description:** A Windows desktop calculator (C# WinForms, .NET 8) for single-server queues. Choose M/M/1, M/G/1 or G/G/1, enter arrival and service times in minutes, and get utilization, Lq, L, Wq and W together with the formulas and step-by-step working.

---

## What it does

Models a shop with one cashier. Instead of simulating, it uses averages and variability of the inter-arrival and service times to predict queue length and waiting time. It checks stability (ρ < 1) while you type, explains input mistakes inline, and shows the formulas with your own numbers substituted.

## Run

1. Extract the project.
2. Double-click `setup_and_run.bat` – it installs the .NET 8 SDK with `winget` if missing, then builds and runs.
   Or open `QueueingModel.csproj` in Visual Studio 2022 and press **F5**.

Requires Windows and .NET 8 (`net8.0-windows`). No extra libraries.

## Project structure

```text
QueueingModel/
├── QueueingModel.csproj
├── Program.cs             # entry point
├── HomeForm.cs            # welcome screen
├── QueueingModelForm.cs   # main calculator UI
├── QueueMath.cs           # formulas + working text
├── Theme.cs               # colours, fonts, Card and UtilBar controls
├── setup_and_run.bat
├── README.md
└── EXPLANATION.md         # plain-language explanation of the theory
```

## How to use

1. On the home page click **Open Queueing Model**.
2. Pick **M/M/1**, **M/G/1** or **G/G/1**.
   - M/M/1: exponential arrivals and service – enter the two means.
   - M/G/1: exponential arrivals, choose the service distribution.
   - G/G/1: choose a distribution for both arrivals and service.
3. Enter values **in minutes**. Each card's footer shows the mean, variance and rate used.
4. The line under the model buttons shows ρ and stability before you calculate. **Calculate** is disabled while an input is invalid or ρ ≥ 1.
5. Press **Calculate** (or Enter). Open **Formulas & working** to see the substitution step by step. **Reset** returns to M/M/1 with defaults.

| Distribution | You enter | Mean | Variance |
|---|---|---|---|
| Exponential (M sides only) | mean | mean | mean² |
| Uniform | minimum, maximum | (min + max)/2 | (max − min)²/12 |
| Normal | mean, variance | mean | variance |
| Constant | value | value | 0 |
| Gamma | mean, variance | mean | variance |

## Formulas

λ = 1 / mean inter-arrival time, μ = 1 / mean service time, ρ = λ/μ, Idle = 1 − ρ. Only **Lq** depends on the model:

| Model | Lq |
|---|---|
| M/M/1 | ρ² / (1 − ρ) |
| M/G/1 | (λ²·σs² + ρ²) / (2(1 − ρ)) |
| G/G/1 | ρ²(1 + Cs²)(Ca² + ρ²Cs²) / (2(1 − ρ)(1 + ρ²Cs²)) |

with Ca² = σa² / (1/λ²) and Cs² = σs² / (1/μ²). For every model: **Wq = Lq / λ**, **W = Wq + 1/μ**, **L = λ·W**.

| Result | Meaning | Unit |
|---|---|---|
| Lq | customers waiting in the queue | customers |
| L | customers in the system | customers |
| Wq | waiting time in the queue | minutes |
| W | time in the system | minutes |
| ρ, Idle | server busy / idle | % |

## Test values

| Model | Inputs | ρ | Lq | L | Wq | W |
|---|---|---|---|---|---|---|
| M/M/1 | arrival mean 5, service mean 4 | 80% | 3.2000 | 4.0000 | 16.0000 | 20.0000 |
| M/G/1 | arrival mean 5; service Constant 4 | 80% | 1.6000 | 2.4000 | 8.0000 | 12.0000 |
| M/G/1 | arrival mean 5; service Uniform(2, 6) | 80% | 1.7333 | 2.5333 | 8.6667 | 12.6667 |
| M/G/1 | arrival mean 5; service Gamma(mean 4, var 8) | 80% | 2.4000 | 3.2000 | 12.0000 | 16.0000 |
| G/G/1 | arrival Uniform(2, 8); service Uniform(2, 6) | 80% | 0.2852 | 1.0852 | 1.4262 | 5.4262 |
| G/G/1 | arrival Gamma(mean 5, var 12.5); service Normal(mean 4, var 1) | 80% | 0.8827 | 1.6827 | 4.4135 | 8.4135 |

Sanity check: G/G/1 with exponential arrivals and service gives exactly the M/M/1 answer.

## Design notes

- Inputs on the left, results on the right; three always-visible model buttons.
- Units beside every input and result; tooltips explain each one.
- Validation while typing: red box + message, Calculate disabled.
- Utilization bar uses colour **and** text: green < 70 %, amber 70–90 %, red > 90 %.

## Technologies

C# · .NET 8 · Windows Forms · queueing theory (M/M/1, M/G/1 and a G/G/1 approximation)

## License

Educational use.
