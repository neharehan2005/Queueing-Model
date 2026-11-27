namespace QueueingModel;

/// <summary>
/// A time distribution described by its parameters. Only the mean and variance matter for the
/// queueing formulas. All times are in MINUTES (variance in minutes squared).
/// </summary>
public class Dist
{
    public string Kind;
    public string Description;      // e.g. "Uniform(min=2, max=6)"
    public string MeanWorking;      // how the mean is obtained, shown in "Formulas & working"
    public string VarianceWorking;  // how the variance is obtained, shown in "Formulas & working"
    public double Mean;             // minutes
    public double Variance;         // minutes^2

    /// <summary>Exponential is only used by the "M" sides (fixed), so the "G" sides never offer it.</summary>
    public static readonly string[] GeneralKinds = { "Uniform", "Normal", "Constant", "Gamma" };

    public static string[] ParamLabels(string kind) => kind switch
    {
        "Exponential" => new[] { "Mean" },
        "Uniform" => new[] { "Minimum", "Maximum" },
        "Normal" => new[] { "Mean", "Variance" },
        "Constant" => new[] { "Value" },
        _ => new[] { "Mean", "Variance" }                 // Gamma
    };

    public static string[] ParamUnits(string kind) => kind switch
    {
        "Exponential" => new[] { "min" },
        "Uniform" => new[] { "min", "min" },
        "Normal" => new[] { "min", "min²" },
        "Constant" => new[] { "min" },
        _ => new[] { "min", "min²" }                      // Gamma
    };

    public static string[] Defaults(string kind, bool arrival) => kind switch
    {
        "Exponential" => new[] { arrival ? "5" : "4" },
        "Uniform" => arrival ? new[] { "2", "8" } : new[] { "2", "6" },
        "Normal" => arrival ? new[] { "5", "1" } : new[] { "4", "1" },
        "Constant" => new[] { arrival ? "5" : "4" },
        _ => arrival ? new[] { "5", "12.5" } : new[] { "4", "8" }   // Gamma
    };

    public static Dist Create(string kind, double[] p)
    {
        var d = new Dist { Kind = kind };
        switch (kind)
        {
            case "Exponential":
                Need(p[0] > 0, "Mean must be greater than 0.");
                d.Mean = p[0]; d.Variance = p[0] * p[0];                    // variance = mean²
                d.Description = $"Exponential(mean={p[0]:0.####} min)";
                d.MeanWorking = $"mean = {p[0]:0.####} min";
                d.VarianceWorking = $"variance = mean² = {p[0]:0.####}² = {d.Variance:0.####} min²";
                break;
            case "Uniform":
                Need(p[0] >= 0, "Minimum cannot be negative.");
                Need(p[1] > p[0], "Maximum must be greater than minimum.");
                d.Mean = (p[0] + p[1]) / 2;                                 // (a+b)/2
                d.Variance = (p[1] - p[0]) * (p[1] - p[0]) / 12.0;          // (b-a)²/12
                d.Description = $"Uniform(min={p[0]:0.####}, max={p[1]:0.####})";
                d.MeanWorking = $"mean = (a + b) / 2 = ({p[0]:0.####} + {p[1]:0.####}) / 2 = {d.Mean:0.####} min";
                d.VarianceWorking = $"variance = (b − a)² / 12 = ({p[1]:0.####} − {p[0]:0.####})² / 12 = {d.Variance:0.####} min²";
                break;
            case "Normal":
                Need(p[0] > 0, "Mean must be greater than 0.");
                Need(p[1] >= 0, "Variance cannot be negative.");
                d.Mean = p[0]; d.Variance = p[1];
                d.Description = $"Normal(mean={p[0]:0.####} min, variance={p[1]:0.####} min²)";
                d.MeanWorking = $"mean = {p[0]:0.####} min (entered)";
                d.VarianceWorking = $"variance = {p[1]:0.####} min² (entered)";
                break;
            case "Constant":
                Need(p[0] > 0, "Value must be greater than 0.");
                d.Mean = p[0]; d.Variance = 0;
                d.Description = $"Constant({p[0]:0.####} min)";
                d.MeanWorking = $"mean = value = {p[0]:0.####} min";
                d.VarianceWorking = "variance = 0 min² (a constant does not vary)";
                break;
            default:   // Gamma, given by its mean and variance
                Need(p[0] > 0, "Mean must be greater than 0.");
                Need(p[1] > 0, "Variance must be greater than 0.");
                d.Mean = p[0]; d.Variance = p[1];
                d.Description = $"Gamma(mean={p[0]:0.####} min, variance={p[1]:0.####} min²)";
                d.MeanWorking = $"mean = {p[0]:0.####} min (entered)";
                d.VarianceWorking = $"variance = {p[1]:0.####} min² (entered)";
                break;
        }
        return d;
    }

    static void Need(bool ok, string msg) { if (!ok) throw new ArgumentException(msg); }
}
