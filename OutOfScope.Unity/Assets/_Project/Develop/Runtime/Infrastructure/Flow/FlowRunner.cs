using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.Flow
{
    public class FlowRunner
    {
        public async UniTask RunAsync(string flowName, IReadOnlyList<IFlowStep> steps, CancellationToken cancellationToken)
        {
            int stepNumber = 0;
            string stepName = string.Empty;

            try
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    IFlowStep flowStep = steps[i];
                    stepNumber = i + 1;
                    stepName = flowStep.Name;

                    Debug.Log($"[Flow] {flowName}: {stepNumber}/{steps.Count} '{stepName}'");
                    await flowStep.ExecuteAsync(cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                Debug.LogWarning($"[Flow] {flowName} canceled at step {stepNumber}/{steps.Count} '{stepName}'");
                throw;
            }
            catch(Exception)
            {
                Debug.LogError($"[Flow] {flowName} failed at step {stepNumber}/{steps.Count} '{stepName}'");
                throw;
            }

        }
    }
}
