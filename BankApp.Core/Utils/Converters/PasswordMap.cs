namespace BankApp.Core.Utils.Converters
{
    public class Maps
    {
        public class MapSection
        {
            public string FirstValue { get; set; }
            public string SecondValue { get; set; }
            public string NumButton { get; set; }
        }

        public class MapItem
        {
            public int IdMap { get; set; }
            public Dictionary<string, MapSection> Sections { get; set; }
        }

        protected static List<MapItem> maps = new()
        {
            new MapItem
            {
                IdMap = 1,
                Sections = new Dictionary<string, MapSection>
                {
                    { "first",  new MapSection { FirstValue = "0", SecondValue = "6", NumButton = "1" } },
                    { "second", new MapSection { FirstValue = "7", SecondValue = "8", NumButton = "2" } },
                    { "third",  new MapSection { FirstValue = "1", SecondValue = "9", NumButton = "3" } },
                    { "fourth", new MapSection { FirstValue = "2", SecondValue = "3", NumButton = "4" } },
                    { "fifth",  new MapSection { FirstValue = "4", SecondValue = "5", NumButton = "5" } }
                }
            },
            new MapItem
            {
                IdMap = 2,
                Sections = new Dictionary<string, MapSection>
                {
                    { "first",  new MapSection { FirstValue = "0", SecondValue = "8", NumButton = "1" } },
                    { "second", new MapSection { FirstValue = "1", SecondValue = "9", NumButton = "2" } },
                    { "third",  new MapSection { FirstValue = "2", SecondValue = "3", NumButton = "3" } },
                    { "fourth", new MapSection { FirstValue = "4", SecondValue = "5", NumButton = "4" } },
                    { "fifth",  new MapSection { FirstValue = "6", SecondValue = "7", NumButton = "5" } }
                }
            },
            new MapItem
            {
                IdMap = 3,
                Sections = new Dictionary<string, MapSection>
                {
                    { "first",  new MapSection { FirstValue = "1", SecondValue = "4", NumButton = "1" } },
                    { "second", new MapSection { FirstValue = "5", SecondValue = "6", NumButton = "2" } },
                    { "third",  new MapSection { FirstValue = "7", SecondValue = "8", NumButton = "3" } },
                    { "fourth", new MapSection { FirstValue = "2", SecondValue = "9", NumButton = "4" } },
                    { "fifth",  new MapSection { FirstValue = "0", SecondValue = "3", NumButton = "5" } }
                }
            },
            new MapItem
            {
                IdMap = 4,
                Sections = new Dictionary<string, MapSection>
                {
                    { "first",  new MapSection { FirstValue = "1", SecondValue = "7", NumButton = "1" } },
                    { "second", new MapSection { FirstValue = "8", SecondValue = "9", NumButton = "2" } },
                    { "third",  new MapSection { FirstValue = "0", SecondValue = "2", NumButton = "3" } },
                    { "fourth", new MapSection { FirstValue = "3", SecondValue = "4", NumButton = "4" } },
                    { "fifth",  new MapSection { FirstValue = "5", SecondValue = "6", NumButton = "5" } }
                }
            },
            new MapItem
            {
                IdMap = 5,
                Sections = new Dictionary<string, MapSection>
                {
                    { "first",  new MapSection { FirstValue = "2", SecondValue = "4", NumButton = "1" } },
                    { "second", new MapSection { FirstValue = "5", SecondValue = "6", NumButton = "2" } },
                    { "third",  new MapSection { FirstValue = "7", SecondValue = "8", NumButton = "3" } },
                    { "fourth", new MapSection { FirstValue = "9", SecondValue = "0", NumButton = "4" } },
                    { "fifth",  new MapSection { FirstValue = "1", SecondValue = "3", NumButton = "5" } }
                }
            },
            new MapItem
            {
                IdMap = 6,
                Sections = new Dictionary<string, MapSection>
                {
                    { "first",  new MapSection { FirstValue = "2", SecondValue = "6", NumButton = "1" } },
                    { "second", new MapSection { FirstValue = "7", SecondValue = "8", NumButton = "2" } },
                    { "third",  new MapSection { FirstValue = "9", SecondValue = "0", NumButton = "3" } },
                    { "fourth", new MapSection { FirstValue = "1", SecondValue = "3", NumButton = "4" } },
                    { "fifth",  new MapSection { FirstValue = "4", SecondValue = "5", NumButton = "5" } }
                }
            },
            new MapItem
            {
                IdMap = 7,
                Sections = new Dictionary<string, MapSection>
                {
                    { "first",  new MapSection { FirstValue = "2", SecondValue = "7", NumButton = "1" } },
                    { "second", new MapSection { FirstValue = "8", SecondValue = "9", NumButton = "2" } },
                    { "third",  new MapSection { FirstValue = "0", SecondValue = "1", NumButton = "3" } },
                    { "fourth", new MapSection { FirstValue = "3", SecondValue = "4", NumButton = "4" } },
                    { "fifth",  new MapSection { FirstValue = "5", SecondValue = "6", NumButton = "5" } }
                }
            },
            new MapItem
            {
                IdMap = 8,
                Sections = new Dictionary<string, MapSection>
                {
                    { "first",  new MapSection { FirstValue = "2", SecondValue = "8", NumButton = "1" } },
                    { "second", new MapSection { FirstValue = "9", SecondValue = "0", NumButton = "2" } },
                    { "third",  new MapSection { FirstValue = "1", SecondValue = "3", NumButton = "3" } },
                    { "fourth", new MapSection { FirstValue = "4", SecondValue = "5", NumButton = "4" } },
                    { "fifth",  new MapSection { FirstValue = "6", SecondValue = "7", NumButton = "5" } }
                }
            }
        };

        public static string? VerifyFirstPosition(string character, MapItem map)
        {
            return VerifyPosition(character, map, "first");
        }

        public static string? VerifySecondPosition(string character, MapItem map)
        {
            return VerifyPosition(character, map, "second");
        }

        public static string? VerifyThirdPosition(string character, MapItem map)
        {
            return VerifyPosition(character, map, "third");
        }

        public static string? VerifyFourthPosition(string character, MapItem map)
        {
            return VerifyPosition(character, map, "fourth");
        }

        public static string? VerifyFifthPosition(string character, MapItem map)
        {
            return VerifyPosition(character, map, "fifth");
        }

        public static string? VerifyPosition(string character, MapItem map, string positionKey)
        {
            if (!map.Sections.TryGetValue(positionKey, out var section))
                return null;

            else if (section.FirstValue == character || section.SecondValue == character)
                return section.NumButton;

            return null;
        }

        //public static string VerifyFirstPosition(string character, MapItem map)
        //{
        //    //maps[0].Sections.First().Value.FirstValue = "0"; // Ensure the first map is initialized correctly
        //    if (map.Sections["first"].FirstValue.ToString() == character)
        //    {
        //        return map.Sections["first"].NumButton;
        //    }
        //    if (map.Sections["first"].SecondValue.ToString() == character)
        //    {
        //        return map.Sections["first"].NumButton;
        //    }

        //    return null;
        //}

        //public static string VerifySecondPosition(string character, MapItem map)
        //{
        //    if (map.Sections["second"].FirstValue.ToString() == character)
        //    {
        //        return map.Sections["second"].NumButton;
        //    }
        //    if (map.Sections["second"].SecondValue.ToString() == character)
        //    {
        //        return map.Sections["second"].NumButton;
        //    }

        //    return null;
        //}

        //public static string VerifyThirdPosition(string character, MapItem map)
        //{
        //    if (map.Sections["third"].FirstValue.ToString() == character)
        //    {
        //        return map.Sections["third"].NumButton;
        //    }
        //    if (map.Sections["third"].SecondValue.ToString() == character)
        //    {
        //        return map.Sections["third"].NumButton;
        //    }

        //    return null;
        //}

        //public static string VerifyFourthPosition(string character, MapItem map)
        //{
        //    if (map.Sections["fourth"].FirstValue.ToString() == character)
        //    {
        //        return map.Sections["fourth"].NumButton;
        //    }
        //    if (map.Sections["fourth"].SecondValue.ToString() == character)
        //    {
        //        return map.Sections["fourth"].NumButton;
        //    }

        //    return null;
        //}

        //public static string VerifyFifthPosition(string character, MapItem map)
        //{
        //    if (map.Sections["fifth"].FirstValue.ToString() == character)
        //    {
        //        return map.Sections["fifth"].NumButton;
        //    }
        //    if (map.Sections["fifth"].SecondValue.ToString() == character)
        //    {
        //        return map.Sections["fifth"].NumButton;
        //    }

        //    return null;
        //}
    }

    public class PasswordMap : Maps
    {
        /// <summary>
        /// Aplica a lógica de mapeamento de senha baseada em um conjunto de mapas predefinidos.
        /// </summary>
        /// <param name="password">Valor recebido no campo senha da tela de login.</param>
        /// <returns>Um <see cref="Tuple"/> que representa um retorno de 2 valores.</returns>

        public static (string mappedPassword, int IdMap) GetMappedPassword(string password)
        {
            string mappedPassword = string.Empty;
            var random = new Random();

            var map = maps[random.Next(0, maps.Count)];
            //var map = maps[Convert.ToInt32(Math.Floor(random.NextDouble() * maps.Count))];

            var splitedPassword = password.ToCharArray(); // Convert string to char array

            foreach (var character in splitedPassword) // Use foreach instead of Array.ForEach
            {
                if (!string.IsNullOrWhiteSpace(Maps.VerifyFirstPosition(character.ToString(), map)))
                    mappedPassword += Maps.VerifyFirstPosition(character.ToString(), map);

                if (!string.IsNullOrWhiteSpace(Maps.VerifySecondPosition(character.ToString(), map)))
                    mappedPassword += Maps.VerifySecondPosition(character.ToString(), map);

                if (!string.IsNullOrWhiteSpace(Maps.VerifyThirdPosition(character.ToString(), map)))
                    mappedPassword += Maps.VerifyThirdPosition(character.ToString(), map);

                if (!string.IsNullOrWhiteSpace(Maps.VerifyFourthPosition(character.ToString(), map)))
                    mappedPassword += Maps.VerifyFourthPosition(character.ToString(), map);

                if (!string.IsNullOrWhiteSpace(Maps.VerifyFifthPosition(character.ToString(), map)))
                    mappedPassword += Maps.VerifyFifthPosition(character.ToString(), map);
            }

            return (mappedPassword, map.IdMap);
        }
    }
}
