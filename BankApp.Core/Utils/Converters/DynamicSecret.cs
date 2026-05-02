namespace BankApp.Core.Utils.Converters
{
    public class DynamicSecret
    {
        /// <summary>
        /// Retorna uma chave secret dinâmica
        /// </summary>
        /// <param name="secret"></param>
        /// <param name="salt"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string GetTemporalDynamicKey(string secret, string salt)
        {
            if (secret is null)
                throw new Exception("Secret não configurado para o app.");

            // Retorna uma chave dinâmica temporal válida por 1 minuto,
            // composta por um token dinâmico de 6 posições e uma chave fixa.

            // Para geração da chave, utiliza-se o dia e o minuto atual com dois dígitos e,
            // um salt (pass-phrase) fixo composto de 10 consoantes.

            // Glossário:
            // T = token dinâmico
            // K = salt (pass-phrase)
            // S = chave dinâmica
            // D = dia atual
            // M = minuto atual
            // N = posição da alteração na chave dinâmica

            var current_timestamp = DateTime.UtcNow.AddHours(-3);

            int T;
            var K = salt;
            var S = secret;
            var D = Convert.ToInt32(current_timestamp.ToString("dd"));
            var M = Convert.ToInt32(current_timestamp.ToString("mm"));

            T = (M == 0) ? 1 : (M + (D - 5)) * 3;
            T = (M % 2 == 0) ? T / 2 : T;
            T = (M > 20) ? T * 3 : (T + 33) * 8;
            T = (D % 2 == 0) ? (T + D) * 4 : T - D;
            T = (D < 10) ? T * D : T * D * 2;
            T = T * 67;
            T = (T < 0) ? T * -1 : T;

            var strT = Convert.ToString(T);

            strT = (strT.Length < 6) ? strT.PadLeft(6, '0') : strT.Substring(0, 6); //Quebra aqui !!!!

            var chrT = strT.ToCharArray();

            for (int i = 0; i < chrT.Length; i++)
            {
                if (i == 1 || i == 3 || i == 4)
                {
                    chrT[i] = (chrT[i].ToString() == "0") ? '1' : chrT[i];

                    chrT[i] = K[Convert.ToInt32(chrT[i].ToString()) - 1];
                }
            }

            strT = new string(chrT); // token dinâmico

            var N = Convert.ToInt32(strT.Substring(0, 1)) + Convert.ToInt32(strT.Substring(2, 1)) + Convert.ToInt32(strT.Substring(5, 1));
            N = (N + 4) * 2;

            var T1 = strT.Substring(0, 2);
            var T2 = strT.Substring(2, 2);
            var T3 = strT.Substring(4, 2);

            S = T1 + S.Remove(0, 2);

            S = S.Remove(N - 1, 2);
            S = S.Insert(N - 1, T2);

            S = S.Remove(S.Length - 2) + T3;

            return S; // chave dinâmica
        }
    }
}
