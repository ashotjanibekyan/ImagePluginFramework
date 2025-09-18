namespace ImagePluginFramework.Core.Parameters;


public abstract class EffectParameter(string name, object value)
{
    public string Name { get; set; } = name;
    public object Value { get; set; } = value;
}

