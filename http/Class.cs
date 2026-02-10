namespace names;
public class User
{
    public string Name { get; set; } = "";
    public int id { get; set; }
}
public class UserPatch
{
    public string? Name { get; set; }
}
public class MixedRequest
{
    public string BodyParam { get; set; } = "";
}