import Foundation

func runOutput() {
    let chunks: [String] = [
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"meTY",
        "wyJANblE8HT+dkmTVg==\",\"nonce\":\"VqVAxxWBo3fsPFa0\",\"authTag\":\"RzWgLyCkKrcjalbT",
        "2LBgSQ==\",\"ciphertext\":\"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",
        "1Z3lEigfC9W5FwxEf8E/uslM7uBs\"}"
    ]
    print(chunks.joined())
}

runOutput()
