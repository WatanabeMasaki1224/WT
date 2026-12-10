using UnityEngine;

[RequireComponent(typeof(TriggerUseController))]
public sealed class TriggerDebugLogger : MonoBehaviour
{
    private TriggerUseController triggerUseController;

    private void Awake()
    {
        triggerUseController = GetComponent<TriggerUseController>();
    }

    private void OnEnable()
    {
        triggerUseController.ActivationRequested += OnActivationRequested;
    }

    private void OnDisable()
    {
        triggerUseController.ActivationRequested -= OnActivationRequested;
    }

    private void OnActivationRequested(TriggerActivationRequest request)
    {
        string mainName = GetTriggerName(request.MainTrigger);
        string subName = GetTriggerName(request.SubTrigger);

        Debug.Log(
            $"発動要求: {request.Kind} / Main: {mainName} / Sub: {subName}",
            this
        );

        if (request.Recipe != null)
        {
            Debug.Log($"合成レシピ: {request.Recipe.RecipeName}", this);
        }

        // テスト中は実際の攻撃処理がないため、
        // ログを出したら使用中状態を解除する。
        triggerUseController.CompleteCurrentUse();
    }

    [ContextMenu("Debug/Test Main")]
    private void TestMain()
    {
        Debug.Log(
            $"メイン要求を受け付けた: {triggerUseController.TryUseMain()}",
            this
        );
    }

    [ContextMenu("Debug/Test Sub")]
    private void TestSub()
    {
        Debug.Log(
            $"サブ要求を受け付けた: {triggerUseController.TryUseSub()}",
            this
        );
    }

    [ContextMenu("Debug/Test Composite")]
    private void TestComposite()
    {
        Debug.Log(
            $"合成弾要求を受け付けた: {triggerUseController.TryUseComposite()}",
            this
        );
    }

    private static string GetTriggerName(TriggerDefinition definition)
    {
        return definition != null ? definition.Id.ToString() : "(空)";
    }
}