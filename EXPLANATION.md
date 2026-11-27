# Queueing Model – Simple Explanation

## The idea
A shop has **one cashier**. Customers arrive at random, and if the cashier is busy they wait.
A queueing model uses **averages** (average time between arrivals, average service time and how variable
they are) to predict, without any simulation, how long people wait and how long the line is.

## What the letters mean
`Arrivals / Service / Servers`
| Letter | Meaning |
|---|---|
| M | Exponential times (random arrivals, also called Poisson arrivals) |
| G | General – any distribution (Uniform, Normal, Constant, Gamma, ...) |
| 1 | one server |

* **M/M/1** – exponential arrivals, exponential service.
* **M/G/1** – exponential arrivals, general service.
* **G/G/1** – general arrivals, general service.

## Inputs (all in MINUTES)
* Arrivals: the time **between** two customers (mean 5 min = one customer every 5 min on average).
* Service: the time to **serve** one customer.
* In M/M/1 only the two means are needed, so no variance is shown. On the general (G) side you can choose Uniform, Normal, Constant or Gamma.
* Each distribution asks for its own values. The software turns them into a **mean** and a **variance**
  (variance is in minutes²); the formulas only use these two numbers.

| Distribution | You enter | Mean | Variance |
|---|---|---|---|
| Exponential (M sides only) | mean | mean | mean² |
| Uniform | minimum, maximum | (min + max) / 2 | (max − min)² / 12 |
| Normal | mean, variance | mean | variance |
| Constant | value | value | 0 |
| Gamma | mean, variance | mean | variance |

## Basic quantities
* λ (arrival rate) = 1 / mean time between arrivals (customers per minute)
* μ (service rate) = 1 / mean service time (customers per minute)
* **ρ (utilization) = λ / μ** – the fraction of time the server is busy
* **Idle = 1 − ρ**
* The queue is stable only if **ρ < 1**. If ρ ≥ 1 customers arrive faster than they can be served and the line
  grows forever, so no averages exist. The screen warns you about this immediately and disables Calculate.

## Results and units
| Result | Meaning | Unit |
|---|---|---|
| Lq | average number of customers **waiting** in the queue | customers |
| L | average number of customers in the **system** (waiting + being served) | customers |
| Wq | average **waiting time** in the queue | minutes |
| W | average time in the **system** (waiting + service) | minutes |

## Formulas
**Only the Lq formula depends on the model:**
| Model | Lq |
|---|---|
| M/M/1 | ρ² / (1 − ρ) |
| M/G/1 | (λ²·σs² + ρ²) / (2(1 − ρ)),  σs² = service variance |
| G/G/1 | ρ²(1 + Cs²)(Ca² + ρ²Cs²) / (2(1 − ρ)(1 + ρ²Cs²)) |

where Ca² = σa² / (1/λ²) and Cs² = σs² / (1/μ²) (σa² = arrival variance, σs² = service variance; 1/λ² and 1/μ² are the squared mean times).

**The rest is the same for every model:**
* Wq = Lq / λ
* W = Wq + 1/μ
* L = λ · W
* ρ = λ / μ, Idle = 1 − ρ

The models are consistent: if the arrivals and the service are both exponential, the G/G/1 formula gives the
same answer as M/M/1, and if only the arrivals are exponential (Ca² = 1) it gives the same answer as M/G/1.

## Worked example (M/G/1: arrival mean 5 min, service Uniform(2, 6))
1. λ = 1/5 = 0.2 per min.
2. Service mean = (2 + 6)/2 = 4 min, so μ = 0.25 per min; variance = (6 − 2)²/12 = 1.3333 min².
3. ρ = 0.2 / 0.25 = 0.8 (80 % busy, 20 % idle).
4. Lq = (0.2² × 1.3333 + 0.8²) / (2 × 0.2) = 0.6933 / 0.4 = **1.7333 customers**.
5. Wq = Lq / λ = 1.7333 / 0.2 = **8.6667 minutes**.
6. W = Wq + 1/μ = 8.6667 + 4 = **12.6667 minutes**.
7. L = λ × W = 0.2 × 12.6667 = **2.5333 customers**.

## Why the distribution matters
Two shops with the same means can behave very differently. More variable service (larger variance) gives
longer queues. With arrival mean 5 and service mean 4 in M/G/1: Constant service (variance 0) gives Lq = 1.6,
Uniform(2, 6) gives 1.73, Gamma with variance 8 gives 2.4, and Exponential service (variance 16) gives 3.2.

## About the screen design
* Inputs on the left, results on the right, so the flow is left to right.
* The model is chosen with three always-visible buttons (no hidden menu).
* Units are shown next to every input and every result.
* Mistakes are caught while typing: the box turns red, a message explains the problem, and Calculate is disabled.
* The utilization bar uses colour and text together (green below 70 %, amber 70–90 %, red above 90 %).
* Hover over any result or input for a short explanation.
