namespace Artificer.ArtificerCode;

// Pure, game-independent policy used by both playability and actual deployment.
public enum DeploymentMode { Build, Refit, Replace }
public readonly record struct DeploymentDecision(DeploymentMode Mode, decimal Cost, bool CanPlay);

public static class DeploymentPolicy
{
    public const int RefitCost = 1;
    public static DeploymentDecision Decide(int occupied, int capacity, bool matching, decimal components, decimal buildCost)
    {
        var mode = occupied < capacity ? DeploymentMode.Build : matching ? DeploymentMode.Refit : DeploymentMode.Replace;
        var cost = mode == DeploymentMode.Refit ? RefitCost : buildCost;
        var valid = occupied >= 0 && capacity > 0 && occupied <= capacity && cost >= 0 &&
            (mode == DeploymentMode.Build || occupied > 0) && components >= cost;
        return new(mode, cost, valid);
    }
}
