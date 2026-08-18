using DevQuest.Models;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;

using System.Diagnostics;
using System.Reflection;

namespace DevQuest.Services
{
    public class CodeExecutionService
    {
        // =====================================================
        // EXECUTE USER CODE
        // =====================================================

        public async Task<CodeExecutionResult> ExecuteAsync(
            string sourceCode)
        {
            CodeExecutionResult result = new();

            // =============================================
            // VALIDATE SOURCE
            // =============================================

            if (!ValidateSource(sourceCode, out string validationMessage))
            {
                result.Success = false;
                result.Error = validationMessage;

                return result;
            }

            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                Assembly? assembly =
                    await CompileSourceAsync(
                        sourceCode,
                        result);

                if (assembly == null)
                {
                    stopwatch.Stop();

                    result.ExecutionTimeMs =
                        stopwatch.Elapsed.TotalMilliseconds;

                    return result;
                }

                result =
                    await ExecuteAssemblyAsync(
                        assembly,
                        result);

                stopwatch.Stop();

                result.ExecutionTimeMs =
                    stopwatch.Elapsed.TotalMilliseconds;

                FinalizeResult(result);

                return result;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                result.Success = false;

                result.Error =
                    ex.ToString();

                result.ExecutionTimeMs =
                    stopwatch.Elapsed.TotalMilliseconds;

                return result;
            }
        }

        // =====================================================
        // VALIDATE SOURCE
        // =====================================================

        private bool ValidateSource(
            string sourceCode,
            out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(sourceCode))
            {
                message = "Source code cannot be empty.";

                return false;
            }

            if (sourceCode.Length > 50000)
            {
                message =
                    "Source code exceeds the maximum allowed length.";

                return false;
            }

            return true;
        }

        // =====================================================
        // COMPILE SOURCE
        // =====================================================

        private async Task<Assembly?> CompileSourceAsync(
            string sourceCode,
            CodeExecutionResult result)
        {
            SyntaxTree syntaxTree =
                CSharpSyntaxTree.ParseText(
                    sourceCode);

            IEnumerable<MetadataReference> references =
     GetMetadataReferences();

            CSharpCompilation compilation =
                CSharpCompilation.Create(

                    assemblyName:
                    $"Submission_{Guid.NewGuid()}",

                    syntaxTrees:
                    new[]
                    {
                        syntaxTree
                    },

                    references:
                    references,

                    options:
                    new CSharpCompilationOptions(

                        OutputKind.ConsoleApplication,

                        optimizationLevel:
                        OptimizationLevel.Release

                    ));

            using MemoryStream stream =
                new();

            EmitResult emitResult =
                compilation.Emit(stream);

            if (!emitResult.Success)
            {
                result.Success = false;

                result.CompilationSucceeded = false;

                result.CompilerOutput =
                    string.Join(

                        Environment.NewLine,

                        emitResult.Diagnostics

                            .Where(d =>
                                d.Severity ==
                                DiagnosticSeverity.Error)

                            .Select(d =>
                                d.ToString()));

                return null;
            }

            result.CompilationSucceeded = true;

            stream.Position = 0;

            byte[] assemblyBytes =
                stream.ToArray();

            Assembly assembly =
                Assembly.Load(
                    assemblyBytes);

            await Task.CompletedTask;

            return assembly;
        }
        // =====================================================
        // EXECUTE COMPILED ASSEMBLY
        // =====================================================

        private async Task<CodeExecutionResult> ExecuteAssemblyAsync(
            Assembly assembly,
            CodeExecutionResult result)
        {
            try
            {
                // =============================================
                // FIND MAIN METHOD
                // =============================================

                MethodInfo? entryPoint =
                    assembly.EntryPoint;

                if (entryPoint == null)
                {
                    result.RuntimeSucceeded = false;

                    result.Error =
                        "Unable to locate the application's Main() method.";

                    return result;
                }

                // =============================================
                // REDIRECT CONSOLE OUTPUT
                // =============================================

                StringWriter outputWriter =
                    new();

                TextWriter originalOutput =
                    Console.Out;

                TextWriter originalError =
                    Console.Error;

                Console.SetOut(
                    outputWriter);

                Console.SetError(
                    outputWriter);

                object?[]? parameters = null;

                if (entryPoint.GetParameters().Length == 1)
                {
                    parameters = new object?[]
                    {
                        Array.Empty<string>()
                    };
                }

                // =============================================
                // EXECUTE
                // =============================================

                object? executionResult =
                    entryPoint.Invoke(
                        null,
                        parameters);

                // =============================================
                // SUPPORT async Main()
                // =============================================

                if (executionResult is Task task)
                {
                    await task;
                }

                Console.Out.Flush();

                Console.Error.Flush();

                // =============================================
                // RESTORE CONSOLE
                // =============================================

                Console.SetOut(
                    originalOutput);

                Console.SetError(
                    originalError);

                result.Output =
                    outputWriter.ToString();

                result.RuntimeSucceeded = true;

                return result;
            }
            catch (TargetInvocationException ex)
            {
                result.RuntimeSucceeded = false;

                result.Error =
                    ex.InnerException?.ToString()
                    ?? ex.ToString();

                return result;
            }
            catch (Exception ex)
            {
                result.RuntimeSucceeded = false;

                result.Error =
                    ex.ToString();

                return result;
            }
        }


        // =====================================================
        // GET METADATA REFERENCES
        // =====================================================

        private IEnumerable<MetadataReference> GetMetadataReferences()
        {
            return AppDomain.CurrentDomain
                .GetAssemblies()
                .Where(a =>
                    !a.IsDynamic &&
                    !string.IsNullOrWhiteSpace(a.Location))
                .Select(a =>
                    MetadataReference.CreateFromFile(a.Location));
        }
        // =====================================================
        // EXECUTE WITH TIMEOUT
        // =====================================================

        private async Task<CodeExecutionResult> ExecuteWithTimeoutAsync(
            Assembly assembly,
            int timeoutMilliseconds = 5000)
        {
            CodeExecutionResult result =
                new();

            Stopwatch stopwatch =
                Stopwatch.StartNew();

            long memoryBefore =
                GC.GetTotalMemory(true);

            Task<CodeExecutionResult> executionTask =
                ExecuteAssemblyAsync(
                    assembly,
                    result);

            Task timeoutTask =
                Task.Delay(
                    timeoutMilliseconds);

            Task completedTask =
                await Task.WhenAny(
                    executionTask,
                    timeoutTask);

            // =================================================
            // EXECUTION TIMEOUT
            // =================================================

            if (completedTask == timeoutTask)
            {
                stopwatch.Stop();

                result.Success = false;

                result.RuntimeSucceeded = false;

                result.Error =
                    $"Execution exceeded the maximum allowed time of {timeoutMilliseconds} ms.";

                result.ExecutionTimeMs =
                    stopwatch.Elapsed.TotalMilliseconds;

                result.MemoryUsageMB =
                    (GC.GetTotalMemory(true) - memoryBefore)
                    / 1024d
                    / 1024d;

                return result;
            }

            result =
                await executionTask;

            stopwatch.Stop();

            result.ExecutionTimeMs =
                stopwatch.Elapsed.TotalMilliseconds;

            result.MemoryUsageMB =
                (GC.GetTotalMemory(true) - memoryBefore)
                / 1024d
                / 1024d;

            return result;
        }

        // =====================================================
        // FINALIZE RESULT
        // =====================================================

        private void FinalizeResult(
            CodeExecutionResult result)
        {
            result.Success =
                result.CompilationSucceeded &&
                result.RuntimeSucceeded;

            if (result.Success)
            {
                result.CompilerOutput =
                    "Compilation completed successfully.";
            }

            result.ExecutedAt =
                DateTime.UtcNow;
        }

        // =====================================================
        // CREATE DEFAULT RESULT
        // =====================================================

        private CodeExecutionResult CreateFailedResult(
            string error)
        {
            return new CodeExecutionResult
            {
                Success = false,

                CompilationSucceeded = false,

                RuntimeSucceeded = false,

                Error = error,

                ExecutedAt = DateTime.UtcNow
            };
        }

        // =====================================================
        // FORMAT OUTPUT
        // =====================================================

        private string NormalizeOutput(
            string output)
        {
            if (string.IsNullOrWhiteSpace(output))
            {
                return string.Empty;
            }

            return output

                .Replace("\r\n", "\n")

                .Trim();
        }
        // =====================================================
        // EXECUTION SUMMARY
        // =====================================================

        public async Task<CodeExecutionResult> RunAsync(
            string sourceCode)
        {
            CodeExecutionResult result =
                await ExecuteAsync(
                    sourceCode);

            if (result.Success)
            {
                result.Score = 100;

                result.XPEarned = 10;

                result.
                    Completed = true;
            }

            return result;
        }

        // =====================================================
        // HEALTH CHECK
        // =====================================================

        public bool IsCompilerAvailable()
        {
            try
            {
                var compilation =
                    CSharpCompilation.Create(
                        "HealthCheck");

                return compilation != null;
            }
            catch
            {
                return false;
            }
        }

        // =====================================================
        // VERSION
        // =====================================================

        public string GetCompilerVersion()
        {
            return typeof(CSharpCompilation)
                .Assembly
                .GetName()
                .Version?
                .ToString()
                ?? "Unknown";
        }
    }
}