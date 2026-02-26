// See https://aka.ms/new-console-template for more information
using AsyncDemoApp;

Console.WriteLine("Hello, World!");

var asyncParallEx = new AsyncParallelExamples();
var cancalletationEx = new CancellationExample();
var tplEx = new TPLExample();
var asyncStreams = new AsyncStreamsExample();


await asyncParallEx.DemoAsync();
await cancalletationEx.DemoCancellAsync();
await tplEx.DemoTPLAsync();
await asyncStreams.DemoAsyncStreams();
