using MoonSharp.Interpreter;
using System;
using UnityEngine;

[MoonSharpUserData]
public class FmodAudioDriver
{
    public int id;
    public string name;
    public Guid guid;
    public int systemRate;
    public FMOD.SPEAKERMODE speakerMode;
    public int speakerChannels;
    public FMOD.OUTPUTTYPE outputType;

    [MoonSharpHidden]
    public FmodAudioDriver(int id, string name, Guid guid, int systemRate,
                          FMOD.SPEAKERMODE speakerMode, int speakerChannels,
                          FMOD.OUTPUTTYPE outputType)
    {
        this.id = id;
        this.name = name;
        this.guid = guid;
        this.systemRate = systemRate;
        this.speakerMode = speakerMode;
        this.speakerChannels = speakerChannels;
        this.outputType = outputType;
    }

    public string GetDisplayName()
    {
        return $"({outputType}) {name}";
    }

    public override string ToString()
    {
        return $"{outputType} Device {id}: {name} ({systemRate} Hz, {speakerMode}, {speakerChannels} channels)";
    }
}