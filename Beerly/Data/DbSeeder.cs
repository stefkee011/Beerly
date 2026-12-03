using Microsoft.EntityFrameworkCore;
using Beerly.Models;
using Beerly.Services;

namespace Beerly.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(BeerlyContext context, ILogger logger)
        {
            await SeedStylesAsync(context, logger);
            await BackfillBeersAsync(context, logger);
        }

        private static async Task SeedStylesAsync(BeerlyContext context, ILogger logger)
        {
            var known = (await context.BeerStyles.Select(s => s.NormalizedName).ToListAsync()).ToHashSet();
            var added = 0;

            foreach (var (name, family) in BeerStyleSeed.All)
            {
                var normalized = NameNormalizer.Normalize(name);
                if (!known.Add(normalized)) continue;

                context.BeerStyles.Add(new BeerStyle
                {
                    Name = name,
                    NormalizedName = normalized,
                    Family = family,
                    Status = ModerationStatus.Verified
                });
                added++;
            }

            if (added == 0) return;

            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} beer styles.", added);
        }

       
        private static async Task BackfillBeersAsync(BeerlyContext context, ILogger logger)
        {
            var beers = await context.Beers
                .Where(b => b.BreweryId == null || b.StyleId == null)
                .ToListAsync();

            if (beers.Count == 0) return;

            var breweries = await context.Breweries.ToDictionaryAsync(b => (b.NormalizedName, b.Country));
            var styles = await context.BeerStyles.ToDictionaryAsync(s => s.NormalizedName);

            
            foreach (var beer in beers)
            {
                var breweryKey = (NameNormalizer.Normalize(beer.Brewery), beer.Country);

                if (beer.BreweryId == null
                    && breweryKey.Item1.Length > 0
                    && beer.Country.Length == 2
                    && !breweries.ContainsKey(breweryKey))
                {
                    var brewery = new Brewery
                    {
                        Name = Truncate(beer.Brewery.Trim(), 100),
                        NormalizedName = Truncate(breweryKey.Item1, 150),
                        Country = beer.Country,
                        Status = ModerationStatus.Verified,
                        Source = "migrated"
                    };

                    context.Breweries.Add(brewery);
                    breweries[breweryKey] = brewery;
                }

                var styleKey = NameNormalizer.Normalize(beer.Style);

                if (beer.StyleId == null
                    && styleKey.Length is > 0 and <= 100
                    && !styles.ContainsKey(styleKey))
                {
                    logger.LogWarning(
                        "Style '{Style}' is not in the standard list; added as a new style, please review it.",
                        beer.Style);

                    var style = new BeerStyle
                    {
                        Name = Truncate(beer.Style.Trim(), 60),
                        NormalizedName = styleKey,
                        Family = "Other",
                        Status = ModerationStatus.Verified
                    };

                    context.BeerStyles.Add(style);
                    styles[styleKey] = style;
                }
            }

            await context.SaveChangesAsync();

            
            foreach (var beer in beers)
            {
                if (beer.BreweryId == null
                    && breweries.TryGetValue((NameNormalizer.Normalize(beer.Brewery), beer.Country), out var brewery))
                {
                    beer.BreweryId = brewery.Id;
                }

                if (beer.StyleId == null
                    && styles.TryGetValue(NameNormalizer.Normalize(beer.Style), out var style))
                {
                    beer.StyleId = style.Id;
                }
            }

            await context.SaveChangesAsync();

            var unlinked = beers.Count(b => b.BreweryId == null || b.StyleId == null);
            logger.LogInformation("Linked {Linked} beers to breweries and styles.", beers.Count - unlinked);

            if (unlinked > 0)
            {
                logger.LogWarning("{Count} beers could not be linked (empty name or invalid country).", unlinked);
            }
        }

        private static string Truncate(string text, int maxLength) =>
            text.Length <= maxLength ? text : text[..maxLength];
    }
}