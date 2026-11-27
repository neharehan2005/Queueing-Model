# Single Server Queueing Model (C# WinForms, .NET 8)

## Run
1. Extract the zip.
2. Double-click `setup_and_run.bat` (installs the .NET 8 SDK with winget if missing, then builds and runs).
   Or open `QueueingModel.csproj` in Visual Studio 2022 and press F5.
No extra libraries are needed.

## How to use
1. Home page -> **Open Queueing Model**.
2. Pick the model with the three buttons: **M/M/1**, **M/G/1**, **G/G/1**.
   * M/M/1: arrivals and service are exponential - enter the two means.
   * M/G/1: arrivals exponential; choose the service distribution.
   * G/G/1: choose a distribution for arrivals and one for service.
   The general (G) side can be Uniform, Normal, Constant or Gamma. Exponential is the fixed choice of the M sides.
3. Fill the values (all in MINUTES). The blue footer of each card shows the mean, variance (not shown in M/M/1) and rate used.
   | Distribution | You enter | Mean | Variance |
   |---|---|---|---|
   | Exponential (M sides only) | mean | mean | mean² |
   | Uniform | minimum, maximum | (min + max) / 2 | (max − min)² / 12 |
   | Normal | mean, variance | mean | variance |
   | Constant | value | value | 0 |
   | Gamma | mean, variance | mean | variance |
4. The line under the buttons shows ρ and whether the queue is stable **before** you calculate.
   Calculate is disabled while an input is invalid or ρ ≥ 1.
5. Press **Calculate** (or Enter). Use **Formulas & working** to see the formulas with your numbers.

## Formulas
Only the Lq formula depends on the model. Everything else is the same for all three.
| Model | Lq |
|---|---|
| M/M/1 | Lq = ρ² / (1 − ρ) |
| M/G/1 | Lq = (λ²·σs² + ρ²) / (2(1 − ρ)) |
| G/G/1 | Lq = ρ²(1 + Cs²)(Ca² + ρ²Cs²) / (2(1 − ρ)(1 + ρ²Cs²)) |

Common to all models:
* λ = 1 / mean time between arrivals, μ = 1 / mean service time
* ρ = λ / μ, Idle = 1 − ρ
* Wq = Lq / λ
* W = Wq + 1/μ
* L = λ · W
For G/G/1: Ca² = σa² / (1/λ²) and Cs² = σs² / (1/μ²), where σa² and σs² are the arrival and service variances. For M/G/1: σs² = service variance.
The working shows how each variance is obtained, for example Uniform: variance = (b − a)² / 12.

## Units
| Symbol | Meaning | Unit |
|---|---|---|
| Lq | customers waiting in the queue | customers |
| L | customers in the system | customers |
| Wq | waiting time in the queue | minutes |
| W | time in the system | minutes |
| ρ, Idle | server busy / idle | % |

## Test values (type these in and compare)
| Model | Inputs | ρ | Lq | L | Wq | W |
|---|---|---|---|---|---|---|
| M/M/1 | mean arrival 5, mean service 4 | 80% | 3.2000 | 4.0000 | 16.0000 | 20.0000 |
| M/G/1 | arrival mean 5; service Constant 4 | 80% | 1.6000 | 2.4000 | 8.0000 | 12.0000 |
| M/G/1 | arrival mean 5; service Uniform(2, 6) | 80% | 1.7333 | 2.5333 | 8.6667 | 12.6667 |
| M/G/1 | arrival mean 5; service Gamma(mean 4, variance 8) | 80% | 2.4000 | 3.2000 | 12.0000 | 16.0000 |
| G/G/1 | arrival Uniform(2, 8); service Uniform(2, 6) | 80% | 0.2852 | 1.0852 | 1.4262 | 5.4262 |
| G/G/1 | arrival Gamma(mean 5, variance 12.5); service Normal(mean 4, variance 1) | 80% | 0.8827 | 1.6827 | 4.4135 | 8.4135 |

Check: G/G/1 with exponential arrivals and exponential service gives exactly the M/M/1 answer.
"# Queueing-Model" 
"# Queueing-Model" 
