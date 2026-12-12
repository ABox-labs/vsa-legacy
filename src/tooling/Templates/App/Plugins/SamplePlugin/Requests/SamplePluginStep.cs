namespace SampleApp.Plugins.SamplePlugin.Requests;

using Umpire.Vsa.Requests;

public abstract record SamplePluginStep<TResult> : IRequest<TResult>;
