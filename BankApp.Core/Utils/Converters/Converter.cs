using Newtonsoft.Json;
using System.Data;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace BankApp.Core.Utils.Converters
{
    public class Converter
    {
        public static int IntParse(object column)
        {
            var valor = Convert.ToInt32(column);

            return valor;
        }

        public static int? IntTryParse(object column)
        {
            if (column == DBNull.Value)
            {
                return null;
            }

            var valor = Convert.ToInt32(column);

            return valor;
        }

        public static long LongParse(object column)
        {
            var valor = Convert.ToInt64(column);

            return valor;
        }

        public static long? LongTryParse(object column)
        {
            if (column == DBNull.Value)
            {
                return null;
            }

            var valor = Convert.ToInt64(column);

            return valor;
        }

        public static char CharParse(object column)
        {
            var valor = Convert.ToChar(column);

            return valor;
        }

        public static char? CharTryParse(object column)
        {
            if (column == DBNull.Value)
            {
                return null;
            }

            var valor = Convert.ToChar(column);

            return valor;
        }

        public static string StringTryParse(object column)
        {
            if (column == DBNull.Value)
            {
                return null;
            }

            var valor = column.ToString();

            return valor;
        }

        public static decimal DecimalParse(object column, bool decimalRound = false)
        {
            var valor = Convert.ToDecimal(column);

            if (decimalRound)
            {
                valor = Math.Round(valor, 2);
            }

            return valor;
        }

        public static decimal? DecimalTryParse(object column)
        {
            if (column == DBNull.Value)
            {
                return null;
            }

            var valor = Convert.ToDecimal(column);

            return valor;
        }

        public static DateTime DateTimeParse(object column)
        {
            var valor = Convert.ToDateTime(column);

            return valor;
        }

        public static DateTime? DateTimeTryParse(object column)
        {
            if (column == DBNull.Value)
            {
                return null;
            }

            var valor = Convert.ToDateTime(column);

            return valor;
        }

        public static byte[] BytesParse(object column)
        {
            if (column == DBNull.Value)
            {
                return null;
            }

            var valor = Encoding.UTF8.GetBytes(column.ToString());

            return valor;
        }

        public static object BytesParse(byte[] content)
        {
            if (content == null)
            {
                return DBNull.Value;
            }

            var valor = Convert.ToBase64String(content);

            return valor;
        }

        public static string BytesBase64Parse(object column)
        {
            if (column == DBNull.Value)
            {
                return null;
            }

            var bytes = Encoding.UTF8.GetBytes(column.ToString());
            var valor = Convert.ToBase64String(bytes);

            return valor;
        }

        public static object DBNullParse(object parametro)
        {
            if (parametro == null)
            {
                return DBNull.Value;
            }

            return parametro;
        }

        public static double DoubleParse(object column)
        {
            var valor = Convert.ToDouble(column);

            return valor;
        }

        public static double DoubleTryParse(object column)
        {
            if (column == DBNull.Value)
            {
                return 0;
            }

            var valor = Convert.ToDouble(column);

            return valor;
        }

        public static bool BooleanParse(object column)
        {
            if (column == null || column == DBNull.Value)
                return false;

            if (bool.TryParse(column.ToString(), out bool result))
                return true;

            return false;
        }

        public static bool? BooleanTryParse(object column)
        {
            if (column == null || column == DBNull.Value)
                return null;

            if (bool.TryParse(column.ToString(), out bool result))
                return result;

            return null;
        }

        public static bool IsEmptyObject(string json)
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.ValueKind == JsonValueKind.Object
                   && !doc.RootElement.EnumerateObject().Any();
        }

        public static T GetFirstObject<T>(string jsonList) => JsonConvert.DeserializeObject<List<T>>(jsonList)[0];


        public static Dictionary<string, string> GetFirstObjectDictionary(DataTable jsonResult) => jsonResult.Rows[0]
                        .Table
                        .Columns
                        .Cast<DataColumn>()
                        .ToDictionary(col => col.ColumnName, col => jsonResult.Rows[0][col.ColumnName].ToString());

        public static T VerifyModels<T>(dynamic model1, dynamic model2)
        {

            foreach (PropertyInfo propPessoa in model1.DadosCliente.GetType().GetProperties())
            {
                // Percorre cada propriedade no objeto IncluirClienteRequest (Origem: Request)
                foreach (PropertyInfo propEndereco in model2.DadosCliente.GetType().GetProperties())
                {
                    // Armazena o valor de cada propriedade de endereço do request
                    var valorEndereco = propPessoa.GetValue(model2.DadosCliente);

                    // Testa se os nomes do objeto 1 é igual ao do objeto 2
                    // Valor Endereco is not null, garante que não vou substituir os dados presentes no objeto (model) com dados nulos vindos do objeto (BankRequest)
                    if (propPessoa.Name == propEndereco.Name && valorEndereco != null)
                    {
                        propPessoa.SetValue(model1.DadosCliente, valorEndereco);
                    }
                }
            }

            return (T)Convert.ChangeType(model1, typeof(T));
        }

        public static string UNZIP(string compressedText)
        {
            byte[] gZipBuffer = Convert.FromBase64String(compressedText);

            using (var memoryStream = new MemoryStream(gZipBuffer))
            using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
            using (var outputStream = new MemoryStream())
            {
                gZipStream.CopyTo(outputStream);
                return Encoding.UTF8.GetString(outputStream.ToArray());
            }
        }

        public static string ZIP(string text)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(text);

            using (var memoryStream = new MemoryStream())
            {
                using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
                {
                    gZipStream.Write(buffer, 0, buffer.Length);
                }

                return Convert.ToBase64String(memoryStream.ToArray());
            }
        }

        public static string CleanValue(object value)
        {
            if (value is null)
                return string.Empty;

            return Regex.Replace(value.ToString(), @"[^\d]", "").Trim();
        }

        public static string NormalizeApiResponse(object value, int statusCode)
        {
            var content = value?.ToString() ?? "";

            return content switch
            {
                // Erro 404 disparado pelo framework quando a aplicação não identifica a rota
                "" => throw new Exception("Recurso não encontrado, verifique a rota!"),

                // Erro 404 disparado pelo recurso quando o dado não é encontrado
                "{}" => null, //[]

                // Erro 404 disparado pelo recurso quando o dado não é encontrado
                "[]" => "[]", //null

                // JSON com propriedade "description" retornada no response [Gateway]
                var json when IsJson(json) && TryGetJsonProperty(json, "description", out var output) => throw new Exception(output),

                // JSON com propriedade "mensagem" retornada no response [Autbank/Gateway]
                var json when IsJson(json) && TryGetJsonProperty(json, "mensagem", out var output) => throw new Exception(output),

                // JSON com propriedade "message" retornada no response [Autbank]
                var json when IsJson(json) && TryGetJsonProperty(json, "message", out var output) => throw new Exception(output),

                // JSON (Object) com propriedade não mapeada no response
                var item when item.StartsWith("{") && item.EndsWith("}") => item,

                // JSON (List) com objeto não mapeado no response
                var item when item.StartsWith("[") && item.EndsWith("]") => item,

                // Qualquer outro conteúdo
                _ => content
            };

        }

        private static bool IsJson(string input)
        {
            return (input.StartsWith("{") && input.EndsWith("}")) ||
                   (input.StartsWith("[") && input.EndsWith("]"));
        }

        private static bool TryGetJsonProperty(string json, string property, out string value)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty(property, out var prop))
                {
                    value = prop.GetString() ?? "";
                    return true;
                }
            }
            catch
            {
                // não é um JSON válido
            }

            value = "";
            return false;
        }
    }
}
