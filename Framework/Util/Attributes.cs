namespace MoreToolEnchantments.Framework.Util;

[AttributeUsage(AttributeTargets.Class)]
public class Registrable : Attribute { }

[AttributeUsage(AttributeTargets.Class)]
public class LaunchRegistrable : Attribute { }

[AttributeUsage(AttributeTargets.Class)]
public class Enchantment : Attribute { }

[AttributeUsage(AttributeTargets.Class)]
public class Command : Attribute { }
