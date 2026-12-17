#include <stdio.h>
#include <stdlib.h>

int main(void) {
    const char * const chunks[] = {
        "{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"k",
        "df\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"CZeE",
        "vCXiXWp4/M2cWgRyWQ==\",\"nonce\":\"SgiOB2MXKOSaq8Ic\",\"authTag\":\"VW9GeW/Wq1yI+xMJ",
        "eUtfPw==\",\"ciphertext\":\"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",
        "6WqWR6sDEAorG/+FFspDCcMMWKA=\"}"
    };
    for (size_t i = 0; i < sizeof(chunks) / sizeof(chunks[0]); ++i) {
        fputs(chunks[i], stdout);
    }
    fputc('\n', stdout);
    return EXIT_SUCCESS;
}
