public partial class BankCrystal : RigidBody2D
{

    private static readonly PackedScene Scene = GD.Load<PackedScene>("uid://crk44iixtjpq4");

    public static BankCrystal Create()
    {
        var node = Scene.Instantiate<BankCrystal>();
        return node;
    }

}
