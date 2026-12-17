import java.nio.charset.StandardCharsets;
import java.util.Objects;

public class Main {
    public static void main(String[] args) {
        Objects.requireNonNull(StandardCharsets.UTF_8);
        System.out.println("{\"format\":\"encrypted-file-envelope-v1\",\"version\":1,\"cipher\":\"AES-256-GCM\",\"kdf\":\"Argon2id\",\"memoryKiB\":65536,\"iterations\":3,\"parallelism\":4,\"salt\":\"j448spOL5Esn6LK3Iz060A==\",\"nonce\":\"abbipjbrjg+AuI/b\",\"authTag\":\"AXi01bVWabnnG98qdgQ81g==\",\"ciphertext\":\"cx/Rz35h4pils824cVCZhhflQpCdAxRgobpRjnhcCue0ZCIJuaC5AZpeF/opindcCVIcfXECh9e/KQnV+fbs3ekDhxJ9MEIVUUloIJUGRmQY9NKnq/GtUHncT9x3U2gVx/VA4JDpGz6HYe8mnkSei7gpshO5WfNA57l9QZ3OTGfgkLkjRWAmQHmzstuNtpZRJ0VGUm2BGzkau35FagS8StKW82J76GfIpZU7jJXUTe2IWNWHKvLdYhvdWJpYsa51HQc3bfV99DH7EF4gKMqD05NxQeQZtdbnAdYa+5w2e/NnM83jgk+T400Q/mNzahmaqNHfSoz4+INNgkwwdsH8vO9W20EATxlDe2G/vrzZmUOUh9yZZtS/ezAfYm/BdrKBc0MY7MtcEbDcZb3fjfQ6RbBhyxguz7BWNxDkbwr+YXQBeEg8yDWsK+ontl/vWTBi1vCPZl/1y1GoFZEZ2xSfzuQoIJsSF6Gcz3leK1aMAZy9GN4ot6Mixv8Lll9IGAZtmsAbPrE6p3CjEI93p6zCZYg9rGMgW7k0NQWzwIfMJ3Q6iUvQfq+8PhkVn1nTmQqcPobEEf/3We3JaBZvcePFeNahTLNqqaxFDOE6bE6JWoPofe6pJpvdV0BFl6huHbwaq3mvvp9g1UwbyVVn01PxqMrsCoeKNwl2cX+ZCJ/GHQdZp1lftZKFjxzbD6YiTl4GRxbptzarFuxzKuO7Gko/IsxABJ+Ypk5r/Ap34/8/DeRcbV3w5oHgiGVOuliFNl4ED/5yLecub2QGAicfW9h0GeAXGwc5wAqngnZlzmH1hu/KP0qYgCqu+mQ0Fg==\"}");
    }
}
