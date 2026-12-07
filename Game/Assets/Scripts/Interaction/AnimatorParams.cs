using UnityEngine;

// Safe helpers for driving E's Animator from interaction scripts.
// Agreed parameter names: Awake (bool), Withered (bool), Bounce (trigger), Collect (trigger), Open (bool).
// If there is no Animator, no controller, or the parameter is missing, the call simply does nothing,
// so objects still work with placeholder art.
public static class AnimatorParams
{
    public const string Awake = "Awake";
    public const string Withered = "Withered";
    public const string Bounce = "Bounce";
    public const string Collect = "Collect";
    public const string Open = "Open";

    public static void SetBool(Animator animator, string name, bool value)
    {
        if (Has(animator, name, AnimatorControllerParameterType.Bool)) animator.SetBool(name, value);
    }

    public static void SetTrigger(Animator animator, string name)
    {
        if (Has(animator, name, AnimatorControllerParameterType.Trigger)) animator.SetTrigger(name);
    }

    private static bool Has(Animator animator, string name, AnimatorControllerParameterType type)
    {
        if (animator == null || animator.runtimeAnimatorController == null || !animator.isActiveAndEnabled) return false;
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.type == type && p.name == name) return true;
        }
        return false;
    }
}
