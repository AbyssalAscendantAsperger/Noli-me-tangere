using System;
using System.Text;

namespace Application
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string[] chunks = new string[]
            {
                "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"iJPW",
                "qaKaeTdEZ+C7AyJ7Hw==\",\"nonce\":\"1z6tnbupJMm+K8sr\",\"authTag\":\"aW7e4AGk6pd0ExvZ",
                "CGFMWQ==\",\"ciphertext\":\"PSWlOa1TGAZRDPZV0aatUanbO0w1dnhjPHTHu0vFJhmFQ5U2116y",
                "UY6RevZd2Sk+CWYR9ewDx1MpFVIyqXVgDESbkuVStqY2AZI4FG8Hhb13nDR/ABEMNYyNp2RbEPt6",
                "A2Sv+/zS6kqyrPdbMBCvftrXAEvgN85cly6p40kGkJP7OstqchO3G4g3Pkp7GlYRVCXyIPdKF1N2",
                "qQAYBRwuKbHMj9Os+tiOFSySRZ5z+0w03X54XZ1EWNzOb2KxdyEuGMMsHL7SDFatNvP1f65jJRQP",
                "KG+Kytyzabme/+rklD1N6rZB/Kq5Z1n7dacI48foiau8CZJQ0TMPCr3IfOpG5EdiBf1tPiS7hGzf",
                "5UzzjESdA4S4mY4VgSnXIbi4/w8cc7iPaBCJ9oaCqii6d4p2BX9ej4BmVYAbCngRcr9v7MrB7ht5",
                "AO3idrKCovKTTTNhYuIUZ51gS6S+48Tu/xM99XgWrbNECJk096H7fZlfqsiweTeQ5iOwkxKS+TR6",
                "5yiX/1EY7kaUKu9yGMIaBtmeYp+TPjNMz98n+NtJFk2o7BPb6TKw1QsPdSm5dlxYnmHJRKlc4Spi",
                "SLdPpA42niQ4Q+v0wvBWGxp0hAR3/xJh6Zz3D/m2n2E41aaysgvm4sae+JwmsO3cwQpzY/SqYyoY",
                "9df7D35BOqxgEvSfOq6AnzxjmqvS0ZCHx1kQ3jbuhxDtG/E65qLH2i5dZW0yczBNdzUM4Kz5+Cb7",
                "Mwx88DFJ3fKElESC/1JL5afayHTPV9tMLHN66e+S+H9GrCaFPyszOU7koIjvj/ZAEC2vlrCg4BdF",
                "GugryXbMJodFzS0uZy62bTdNDVQTRe4tWOFmK7t6oNNVfE0E8xOrA1Vi0aAMNrr8jS/NPVHqHo6R",
                "3zOqbnL2GOf0yhAjSwAWysjA4xc3ZcquszQoXmG4Mbugb7mw+2dtNnHPXE5t46KTO82cvSOT3Ena",
                "+G1gZBeHHumkNX1ac2QFrNdIUCjKCkmYOLGkpg48B7m2HN4QbXb979NxkpiKOaX4EC+PYafFZAnN",
                "0laoFvISMKiKKHRnth4oi7TLo7K/zezfEWz3PJ/icazO/HmnpTRiFu3c4WFH50m2OCgQpUnc4Roy",
                "zdgnvWrxtVaaiJ0zf8HeKa8AyjTDosbxM61TJl/iZfaIvB9A1Ju5u28E9sdt5UvYNpRlF+tD9TLq",
                "YHEL4Jlo7PbM5VWpsziM1998/oqUirgGrwniFbNAiJrcMcNcGN9boT/BcyjejO4tm5pl8Q6lPEgX",
                "/koc3o624RKjiDN+wGL6ltrwMnmB5/UtRta5PjxpTzXhP5zs9Uqke2cbkf+XMQW8dsU5SOG/JAKJ",
                "a9Fvg4coTzSf8/hMwDzWW7BrBgrDEVHRMd7UtrzM3PagUNi1dx0BY4roSKwWyOoBamYs1nVdchRp",
                "pGVl\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
