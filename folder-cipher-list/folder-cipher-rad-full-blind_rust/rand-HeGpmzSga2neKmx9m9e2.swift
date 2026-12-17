import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Ssmf",
        "9kytXohSQA8RJiEyLg==\",\"nonce\":\"seFkJYPGWf3mkCYE\",\"authTag\":\"hynC4pHWyQ9Bj1fB",
        "lswuIQ==\",\"ciphertext\":\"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",
        "nDieNm/5DZ5zxII=\"}"
    ]
    print(chunks.joined())
}

runOutput()
