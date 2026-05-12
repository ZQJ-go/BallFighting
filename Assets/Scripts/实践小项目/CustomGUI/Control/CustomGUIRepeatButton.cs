using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CustomGUIRepeatButton : CustomGUIControl
{
    // 原有：持续按下事件（每帧触发）
    public event UnityAction clickEvent;
    // 新增：按钮抬起事件（仅在松开瞬间触发一次）
    public event UnityAction onPointerUpEvent;

    // 记录上一帧的按钮状态（是否被按下）
    private bool isPressedLastFrame = false;

    protected override void StyleOffDraw()
    {
        // 检测当前帧按钮是否被按下
        bool isPressedNow = GUI.RepeatButton(guiPos.Pos, content);

        // 1. 触发持续按下事件（原有逻辑）
        if (isPressedNow)
        {
            clickEvent?.Invoke();
        }

        // 2. 检测“抬起”动作：上一帧按下，当前帧未按下
        if (isPressedLastFrame && !isPressedNow)
        {
            onPointerUpEvent?.Invoke();
        }

        // 3. 更新“上一帧状态”为当前状态（供下一帧判断）
        isPressedLastFrame = isPressedNow;
    }

    protected override void StyleOnDraw()
    {
        // 与 StyleOffDraw 逻辑一致，只是多了 style 参数
        bool isPressedNow = GUI.RepeatButton(guiPos.Pos, content, style);

        if (isPressedNow)
        {
            clickEvent?.Invoke();
        }

        if (isPressedLastFrame && !isPressedNow)
        {
            onPointerUpEvent?.Invoke();
        }

        isPressedLastFrame = isPressedNow;
    }
}