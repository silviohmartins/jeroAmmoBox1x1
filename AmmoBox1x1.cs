using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace jeroAmmoBox1x1;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 10)]
public class AmmoBox1x1(ISptLogger<AmmoBox1x1> logger, TemplateTable templateTable) : IOnLoad
{
    // Ammo Box Parent ID
    private const string Parent = "543be5cb4bdc2deb348b4568";

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var ammoBox = 0;

        foreach (var item in templateTable.Items.Values.Where(item => item.Parent == Parent))
        {
            if (item.Properties is null) continue;

            // Change size to 1x1
            if (item.Properties.Width == 2 && item.Properties.Height == 1)
            {
                item.Properties.Width = 1;
                ammoBox++;
            }

        }

        logger.Info($"[JERO] {ammoBox} ammo boxes adjusted!");
        return Task.CompletedTask;
    }
}
