using System;
using System.Collections;
using UnityEngine;

public sealed class CoroutineWaiter : CustomYieldInstruction
{
    private readonly IEnumerator _routine;
    private readonly MonoBehaviour _runner;
    private bool _finished;
    private Coroutine _handle;

    public override bool keepWaiting => !_finished;

    public CoroutineWaiter(IEnumerator routine, MonoBehaviour runner = null)
    {
        if (routine == null)
            throw new ArgumentNullException(nameof(routine));

        _routine = routine;
        _runner = runner != null ? runner : ScreenEffectManager.Instance;

        if (_runner == null)
            throw new InvalidOperationException(
                "CoroutineWaiter 需要一个 MonoBehaviour 来驱动协程，" +
                "但 ScreenEffectManager.Instance 为 null，且未传入 runner。");

        _handle = _runner.StartCoroutine(RunWrapper());
    }

    private IEnumerator RunWrapper()
    {
        try
        {
            yield return _routine;
        }
        finally
        {
            _finished = true;
        }
    }
    public CoroutineWaiter WaitForCompletion() => this;

    public void Stop()
    {
        if (_handle != null && _runner != null)
        {
            _runner.StopCoroutine(_handle);
            _handle = null;
        }
        _finished = true;
    }
}