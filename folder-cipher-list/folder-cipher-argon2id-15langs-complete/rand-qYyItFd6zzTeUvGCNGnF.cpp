#include <iostream>
#include <cstdlib>

int main() {
    std::ios::sync_with_stdio(false);
    const char* const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"Dap0",
        "56CeBDU1dgTBtwBxlg==\",\"nonce\":\"+4N4zgeQq2W09WWM\",\"authTag\":\"RBGAwK6e7PKCFfbP",
        "IgX/Ug==\",\"ciphertext\":\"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\"}"
    };
    for (const char* part : chunks) {
        std::cout << part;
    }
    std::cout << '\n';
    return EXIT_SUCCESS;
}
