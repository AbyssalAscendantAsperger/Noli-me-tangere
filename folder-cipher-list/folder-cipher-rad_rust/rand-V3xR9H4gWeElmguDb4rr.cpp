#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"tXsg",
        "d8aSNUhjgk6PmasKfQ==\",\"nonce\":\"gSc8I5FJb/WV/R9e\",\"authTag\":\"59yfy5f0suSLn0y1",
        "p7MHYQ==\",\"ciphertext\":\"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",
        "m5n0QvWFL2psKw==\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
