namespace AutomataForge.Core;

/// <summary>
/// A minimal RGB color value. Core stays free of any UI framework reference (WPF, etc.);
/// the App layer maps this to whatever pixel format it needs.
/// </summary>
public readonly record struct RgbColor(byte R, byte G, byte B);
