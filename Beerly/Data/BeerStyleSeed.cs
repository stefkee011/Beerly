namespace Beerly.Data
{
    public static class BeerStyleSeed
    {
        public static readonly (string Name, string Family)[] All =
        {
            // Lager
            ("Lager", "Lager"), ("Pale Lager", "Lager"), ("Light Lager", "Lager"), ("American Lager", "Lager"),
            ("Pilsner", "Lager"), ("Czech Pilsner", "Lager"), ("German Pilsner", "Lager"), ("Helles", "Lager"),
            ("Dunkel", "Lager"), ("Dark Lager", "Lager"), ("Amber Lager", "Lager"), ("Vienna Lager", "Lager"),
            ("Märzen", "Lager"), ("Oktoberfest", "Lager"), ("Schwarzbier", "Lager"), ("Kellerbier", "Lager"),
            ("Rauchbier", "Lager"), ("Bock", "Lager"), ("Maibock", "Lager"), ("Doppelbock", "Lager"),
            ("Eisbock", "Lager"), ("Dortmunder Export", "Lager"), ("India Pale Lager", "Lager"),

            // Ale
            ("Pale Ale", "Ale"), ("American Pale Ale", "Ale"), ("English Pale Ale", "Ale"), ("Amber Ale", "Ale"),
            ("Red Ale", "Ale"), ("Irish Red Ale", "Ale"), ("Brown Ale", "Ale"), ("English Brown Ale", "Ale"),
            ("American Brown Ale", "Ale"), ("Blonde Ale", "Ale"), ("Golden Ale", "Ale"), ("Cream Ale", "Ale"),
            ("Kölsch", "Ale"), ("Altbier", "Ale"), ("Bitter", "Ale"), ("Extra Special Bitter", "Ale"),
            ("Mild", "Ale"), ("Old Ale", "Ale"), ("Strong Ale", "Ale"), ("Scotch Ale", "Ale"),
            ("Barleywine", "Ale"), ("Steam Beer", "Ale"),

            // IPA
            ("IPA", "IPA"), ("American IPA", "IPA"), ("English IPA", "IPA"), ("West Coast IPA", "IPA"),
            ("Hazy IPA", "IPA"), ("Double IPA", "IPA"), ("Session IPA", "IPA"), ("Black IPA", "IPA"),
            ("Brut IPA", "IPA"), ("Belgian IPA", "IPA"),

            // Stout & Porter
            ("Stout", "Stout & Porter"), ("Dry Stout", "Stout & Porter"), ("Milk Stout", "Stout & Porter"),
            ("Oatmeal Stout", "Stout & Porter"), ("Imperial Stout", "Stout & Porter"), ("Pastry Stout", "Stout & Porter"),
            ("Foreign Extra Stout", "Stout & Porter"), ("Porter", "Stout & Porter"), ("Brown Porter", "Stout & Porter"),
            ("Robust Porter", "Stout & Porter"), ("Baltic Porter", "Stout & Porter"),

            // Wheat
            ("Wheat Beer", "Wheat"), ("Hefeweizen", "Wheat"), ("Kristallweizen", "Wheat"), ("Dunkelweizen", "Wheat"),
            ("Weizenbock", "Wheat"), ("Witbier", "Wheat"), ("American Wheat", "Wheat"),

            // Belgian
            ("Belgian Blonde", "Belgian"), ("Belgian Pale Ale", "Belgian"), ("Belgian Dubbel", "Belgian"),
            ("Belgian Tripel", "Belgian"), ("Belgian Quadrupel", "Belgian"), ("Belgian Strong Golden Ale", "Belgian"),
            ("Belgian Strong Dark Ale", "Belgian"), ("Saison", "Belgian"), ("Farmhouse Ale", "Belgian"),
            ("Bière de Garde", "Belgian"),

            // Sour & Wild
            ("Sour Ale", "Sour & Wild"), ("Berliner Weisse", "Sour & Wild"), ("Gose", "Sour & Wild"),
            ("Lambic", "Sour & Wild"), ("Gueuze", "Sour & Wild"), ("Fruit Lambic", "Sour & Wild"),
            ("Flanders Red Ale", "Sour & Wild"), ("Oud Bruin", "Sour & Wild"), ("Wild Ale", "Sour & Wild"),

            // Other
            ("Fruit Beer", "Other"), ("Spiced Beer", "Other"), ("Smoked Beer", "Other"), ("Rye Beer", "Other"),
            ("Radler", "Other"), ("Shandy", "Other"), ("Barrel-Aged Beer", "Other"),
            ("Non-Alcoholic Beer", "Other"), ("Low-Alcohol Beer", "Other"), ("Gluten-Free Beer", "Other")
        };
    }
}