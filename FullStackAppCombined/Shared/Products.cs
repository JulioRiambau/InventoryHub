namespace FullStackAppCombined.Shared;

public record ProductResponse(List<Product> products);
public record Category(int id, string name);
public record Product(int id, string name, double price, int stock, Category category);
