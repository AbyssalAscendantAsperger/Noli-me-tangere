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
                "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"kY4M",
                "GErIOBPjkL0xKdGUwQ==\",\"nonce\":\"gr+EhrzeZ2VAlgV3\",\"authTag\":\"4FUxLth52Q0YU57h",
                "zHk46Q==\",\"ciphertext\":\"1np8QfZgFwI0xAFm3NFk2jFd0W80vxQLp/EcOTe4YqALHsh8hgMG",
                "Zl3eWZxT/vgjZ35QxnXzdzNZROWCRzg0aJLn33N8Ptz5uNjkdAUc3niJ4+T8e/CeQ8Yanyzc6pDu",
                "pD4shvKEw0Nn+RYOZukvK4Z0cfdioZpPA7cLB3urcIN5EEweqcLcBxq9fIco0TAs+Nmu81itVqDq",
                "2fA+WwWujUnpYSBN+D3D6cbcW2dYn+fiismMteYmEhX4u9EunwCCRm/ojbsKhpLD2MqtE0fyvUeP",
                "n5U6F2Be660v6zG4sNktJ0V2RpZsPNRA52JnV89CYQa6GPUS//F92tOefkNJFoCfcvsGT5vyxD6z",
                "h1jzWgU1nPbXrnbmEiafqLWzfwWGClrWv9JtB5MMqfrZeEBx9oRoh0jqoQi133b4lFMgodbObFOv",
                "z63/H1qQSzxLSzf8nYsn0ok7uZRcqTL+8fLfTszbveWX831eAVVZTkJyq2FoyPTIoW40wSW0lryq",
                "A5zQfbHEI8XlJtyWB1E8dqApf/LoPtd3ERdh4jq827FfDpBIDWwonzW/ou/R413RsBtgP0rrIteJ",
                "mIZmNxQg1Z2leP8ppRDrmZCdYj22ws5zdBPISAPHUF13C1GGe1mWCzU8t6GAHRgsKalVM/oHsUY5",
                "Xe9ZSnardPhEhsS7jnAkpbeviuJe2Ph9F5vTCXKphTFFCcMfrpHIVz9nNqZZplWpYzhIIGsKM486",
                "0aVCRthgeRCOU4BuFrw23kFdZ1vVdjpKG622ukgv60pP+/xCQd0H5uxelseenzQH/do4kEYyFea3",
                "sqbATL39JHJPfDlwVdMhlSuAPA8krekQA8CZROZ4XYf+RzgPFKjBK/h9zj4cXIKFV0wJW9/fNRQx",
                "MHoPRwlDyji/VnTOZFmz2yxlgWQVTKUEQC/m2AQ6WP9TzSFd7oC5RbtPGuTCxK4fKD1YVNFCAG1k",
                "Rcv0ZR7GTMwaL7r7CWKMReW6HL2cc4SrYfBjOpQdXb2aYgmbxVPrjoJQPgN0PU2TaT+wlHrWQcHr",
                "Dlj0SONlcLPcmxWWAD5BCnU92EmOYtAydlQiQS1bHjOsz+XaH7CqC11TFC9Nmv1807CK8XgUHruc",
                "YLpeqZNZdeD1JGebtIMfug9Vg+fHvIA+LJe+5XxILf3zlO0F6WL5QzUtUdUJ8THgZpkDZh6JFKBF",
                "vWHJB8yhYaxkHa9CQQQHSF6J93cISMr3wyqjtUHiFM8JZsXFNLBWrNidH28hpwm2LqidqjO2SQqw",
                "1hvQexGROF2OkUmUGrWz5NPqpibns8QKB/r+RG840Gy7UCh7ahcUu9YhuyAQA9GXVXfPvzvVmqzs",
                "clUSy2mh6eOuUwgSCStl4VihJPOXFkIlekjLHK5+6CE2iPa5d7t6rXJTTuceJBNt1NBUJEelTnnR",
                "JpIsHjX1o7MSEBVQknaqfgXXPLtAMv8SRiCwQlLNDkKN2Vsu5iiNoOY5s2RRNbyKopW6OGw6JO8i",
                "Nf+J49f8FgRfV2X6a/WjKXSVs0BUxgEpHS4Z7mPhVw2ecviTk/sr3t+bUQl68tU6pVNoXoVnlbZJ",
                "+/EBX9D4MxrlMASyjr1qbPRrk4Ykblub/ssio3Hl/dDuK+ua2woOUq9DO4uRxkA+shd1tv6Xyuxz",
                "dBpSOudO77ffRI2LxwdT/HUyjaERH2mZIoVl95dvQ/dmzp4lz7dfHp4e2a+//IRnSL/awISB/lJQ",
                "Cjhij6gg9odYzitV6B251C3+nVyMuVlN6OQYynOLg7LQOs1KL93hYa2bsMhtYfz9JUDHkVGhqJGV",
                "8aoo+VUkfxYFX9HgsnLH75UvBPZ27Qy+0Ai5PRHnne3qTPiiDt+k6b8EfFTrngwl5ynztNUbxbPQ",
                "zQGdS+BOjgBGLj9peo+4/7DK9XqIzUpX5H9ilNQznKjtO2ZLldBCw0HTOiP25VsJytoNxxN1MV+y",
                "DP0utw/+VglG4Liy3lmy/IBSlHq+S4U7xl59p3NgrCGniltAtlb7DrR5o6WLKa4ZVmGjbCnpDfj7",
                "LlRrSP8HDow7OSmDv6dbdRzTAkyw/IccYkH9t9TEstv2p2JdXLxrlj4NFZtbMoygrGM/vAPpEQic",
                "hHsKOKiqe8QfrGwLnX5KoiUHFWSeLCSheEG9tlR3Q6dR/qQszIh2/P+JEKN+3c7RxBnpnhiezV/i",
                "cY/6K509OZvw7c9g8CyFbmIRi7/AWUD5qVnpuj4F7LFeOxLkaBfmzYz7cNCKkHpWLFL9lFc6wJ//",
                "bKJ60WGiv3osdnuuNyaDnb4laTXH3XmtbuxeXyGH4UN4306HJj+SAdcbFyDDYy0B0KDskyGfj4UU",
                "AnjQLju2kMat7zf9AObSWNcfLR47ouwMEZmnkt3v2dLkt3DgEzNbYrV3+S/N9O52kwbHS1fKXkQF",
                "A9BStNGq/uKQgfGJYJNq+yUtSuPBVqIFuyHS/OZk0O86L2BBCMzdbgxi+dN7rbHzRMZ2Y4K6EHPG",
                "CqnRle408/HHupYqFLONadOFzLh+dNh6lRJWmdDswii3NOPQlqCTOIAaofNqcp6xnd3nwqCaykJj",
                "4JoO2BdcfyiR5xkVm8IE/2nOpuo8MatfDunSPUxSIJdcAs7SQ9OTUln5KHHAWxtvrLaWCA8Kow84",
                "9GDp5epyLJeAqZ1rXaDlAIqRj1WZ0tctbBwHz9JappesnoSDiMVeok1BTjPq5ewy9GvHxGcTQU4L",
                "ENQM9y+isQuMi4fbY4PVfwwx6KX0k0Ajh0Qh5/GEO2FOK2EurH+AddL3cJBcqacXWCAORvvJ3tmF",
                "fZijkLKYd1dsVbENfIHBVxcez4wUlB98NlyUvntssth7RXDarfnc7cRLZ7E0D/r18b73dI3Xc+R4",
                "Xq2D4ZbUci8lmZjru4KFYYpzkriKaQt9TYZSQcVQwes0+J6bjbwSq/u3qTcoSENJtf4/glAMa2xG",
                "3L+h05eXMJKjagEovZvu/a4i8JyfgAOMJk81DZlZqWQhRRIqthbtfnNeIo24J4DE5YPeJPlMuxNI",
                "bP2tjzO4iCfY0MzJUgOfyS6+rgJPCwc8vv/SVntgHEyXzguvXda+UuQpqeVRR54mJ0f1IBSUTMBE",
                "rLp4WE9n7pmWrbgVZhw3NgBLfTUY7fjwi+I7fSFs5H2GhkMCCb3eYuvNQ6W/UdERs2pdnNjHkT7T",
                "i2BjNBige1x1B829CcjbwDpksJpJ86c/o8Xoz4rCjoKKfx/CNDSZfUj/Sb99EELv8+nSZp6Trknf",
                "43TRfukaAqV3cbuKONgJ5ARjtaCkN9q3iAVweYp00RcGdkhC2QOskGzbVUw8WPs38I3hM/8HjV7d",
                "TpG8bzKg+AZ9YYMRNgZKl2BJLgw1+WR1B0tqTMgiz2Iu6RBC5MFuf8HES3v2+cdsA5GsV79eCxF0",
                "CQMT0mlvD3/AEzxQG7cwexPCs4eyvnBNDZFVdywrgok4Qt7lPxWsI1er0sAG6IsLaKHSgk6rIYfK",
                "FoTmEDlqFl2d52uvoYpPLxBEWFwQsHnSEVQykUy/ytZKPHXEs3jWAEgqv+lapFOjJK5GR7tK19Ro",
                "5gC8qRMbb+2b+SqBdfDhGb7gR1JHaAJvccKrhjmMeKypJS8HjbdUtUv48Jo833VGAoTGa2J9QNaM",
                "qJd3qtXRkahLHVO8fQOeJh7/MpMzpEvjzFplRFePSY7uC2Ah5MCRWS1/apSfGYF9VXfZGr91/2jW",
                "oOxMD4FSrGcxFbUgDnpfFIw2Ja/+oyWyd8bwOPpgB6ffZYSqx1Dn9qFzFoKzlQtML8YQ2QhQ4LOt",
                "GJsMN4sc9jBi5CtPuR3cF1t70kaGtV08dRo2aBaMxSuoSCEx0t4R4PV3ghrLeHICLzf/yGqtsN6o",
                "FWYnoCnvm/FelB4MqOzFxVw46Ql0Q0hetfR5lg1ChUnjiuu8rVarf6bTcZ0/UmLCmU/bd+f0PedH",
                "9AO79h8f6GWtPiJmrLpCbRK17ovdkkYvpcLHS7IMH+5gxUZDAHN84R2WscPUO4ekNYwioRAy7aAo",
                "lMezy/6oG+RQepPjNJE52tRnJTb1hPoL0rR2Tg93+HVvJKV+ijU/cQzMw0dK3idIrmxLdOUb/fAg",
                "zdNj80jeA1z/SA8zQT3+KpcRlzPZVq6ZmiAx4hYOaY/nQVXKrYhBdoGPiAo1mrhgXMVZ13IJHvXt",
                "7LDUYf/G/GRo6/yd/1eMxCvlJLQQVLw=\"}"
            };
            Console.WriteLine(string.Concat(chunks));
        }
    }
}
