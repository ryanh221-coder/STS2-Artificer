using Artificer.ArtificerCode;

int tests = 0;
void Check(int used, int cap, bool match, decimal parts, decimal buildCost, DeploymentMode mode, decimal cost, bool playable)
{
    var result = DeploymentPolicy.Decide(used, cap, match, parts, buildCost);
    if (result != new DeploymentDecision(mode, cost, playable))
        throw new Exception($"Unexpected decision: {used}/{cap}, matching={match}, parts={parts}, build={buildCost}: {result}");
    tests++;
}
Check(0, 3, false, 3, 3, DeploymentMode.Build, 3, true);
Check(2, 3, true, 2, 3, DeploymentMode.Build, 3, false);
Check(2, 3, true, 3, 3, DeploymentMode.Build, 3, true);
Check(3, 3, true, 1, 5, DeploymentMode.Refit, 1, true);
Check(3, 3, true, 0, 2, DeploymentMode.Refit, 1, false);
Check(3, 3, false, 4, 5, DeploymentMode.Replace, 5, false);
Check(3, 3, false, 4, 4, DeploymentMode.Replace, 4, true);
Check(3, 4, true, 4, 4, DeploymentMode.Build, 4, true);
Check(4, 4, true, 1, 4, DeploymentMode.Refit, 1, true);
Check(4, 3, true, 9, 3, DeploymentMode.Refit, 1, false);
Check(0, 0, false, 9, 3, DeploymentMode.Replace, 3, false);
Check(0, 3, false, 9, -1, DeploymentMode.Build, -1, false);
Check(1, 3, false, 0, 0, DeploymentMode.Build, 0, true);
Console.WriteLine($"PASS: {tests} deployment policy checks.");
