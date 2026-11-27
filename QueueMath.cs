using System.Text;

namespace QueueingModel;

public class QResult
{
    public double Lambda, Mu, Rho, Idle;   // rates are customers per minute
    public double Lq, L;                   // customers
    public double Wq, W;                   // minutes
    public string LqFormula;               // the only formula that depends on the model
    public string Working;                 // step-by-step substitution
}

/// <summary>
/// Single-server queue formulas. Times in minutes.
/// Only the Lq formula depends on the model; Wq, W, L, ρ and idle are the same for every model.
/// </summary>
public static class QueueMath
{
    public static QResult Solve(string model, Dist arr, Dist svc)
    {
        double ea = arr.Mean, es = svc.Mean;
        double lambda = 1 / ea, mu = 1 / es, rho = lambda / mu;
        if (rho >= 1)
            throw new ArgumentException(
                $"System is unstable: ρ = λ/μ = {rho:F4} is not less than 1. " +
                "Customers arrive faster than the server can serve them, so the queue grows forever.");

        var r = new QResult { Lambda = lambda, Mu = mu, Rho = rho, Idle = 1 - rho };
        var w = new StringBuilder();
        w.AppendLine($"λ = 1 / mean time between arrivals = 1 / {ea:0.####} = {lambda:0.######} customers/min");
        w.AppendLine($"μ = 1 / mean service time          = 1 / {es:0.####} = {mu:0.######} customers/min");
        w.AppendLine($"ρ = λ / μ = {lambda:0.######} / {mu:0.######} = {rho:F4}      Idle = 1 − ρ = {1 - rho:F4}");
        w.AppendLine();

        switch (model)
        {
            case "M/M/1":
                r.LqFormula = "Lq = ρ² / (1 − ρ)";
                r.Lq = rho * rho / (1 - rho);
                w.AppendLine($"Lq = {rho:F4}² / (1 − {rho:F4}) = {r.Lq:F4} customers");
                break;

            case "M/G/1":
                r.LqFormula = "Lq = (λ²·σs² + ρ²) / (2(1 − ρ))        (σs² = service variance)";
                r.Lq = (lambda * lambda * svc.Variance + rho * rho) / (2 * (1 - rho));
                w.AppendLine($"σs² = service variance = {svc.Variance:0.####} min²");
                w.AppendLine($"Lq = ({lambda:0.######}² × {svc.Variance:0.####} + {rho:F4}²) / (2 × (1 − {rho:F4})) = {r.Lq:F4} customers");
                break;

            default:   // G/G/1
                r.LqFormula = "Lq = ρ²(1 + Cs²)(Ca² + ρ²Cs²) / (2(1 − ρ)(1 + ρ²Cs²))\r\n" +
                              "Ca² = σa² / (1/λ²)        Cs² = σs² / (1/μ²)        (σa², σs² = arrival and service variance)";
                double denA = 1 / (lambda * lambda);   // 1/λ²
                double denS = 1 / (mu * mu);           // 1/μ²
                double ca2 = arr.Variance / denA;
                double cs2 = svc.Variance / denS;
                double num = rho * rho * (1 + cs2) * (ca2 + rho * rho * cs2);
                double den = 2 * (1 - rho) * (1 + rho * rho * cs2);
                r.Lq = num / den;
                w.AppendLine($"Ca² = σa² / (1/λ²) = {arr.Variance:0.####} / (1/{lambda:0.######}²) = {arr.Variance:0.####} / {denA:0.####} = {ca2:F4}");
                w.AppendLine($"Cs² = σs² / (1/μ²) = {svc.Variance:0.####} / (1/{mu:0.######}²) = {svc.Variance:0.####} / {denS:0.####} = {cs2:F4}");
                w.AppendLine($"Numerator   = ρ²(1 + Cs²)(Ca² + ρ²Cs²) = {num:F4}");
                w.AppendLine($"Denominator = 2(1 − ρ)(1 + ρ²Cs²)      = {den:F4}");
                w.AppendLine($"Lq = {num:F4} / {den:F4} = {r.Lq:F4} customers");
                break;
        }

        // Same for every model
        r.Wq = r.Lq / lambda;
        r.W = r.Wq + 1 / mu;
        r.L = lambda * r.W;
        w.AppendLine();
        w.AppendLine($"Wq = Lq / λ = {r.Lq:F4} / {lambda:0.######} = {r.Wq:F4} minutes");
        w.AppendLine($"W  = Wq + 1/μ = {r.Wq:F4} + {1 / mu:0.####} = {r.W:F4} minutes");
        w.AppendLine($"L  = λ × W = {lambda:0.######} × {r.W:F4} = {r.L:F4} customers");
        r.Working = w.ToString();
        return r;
    }
}
