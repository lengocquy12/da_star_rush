using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StarRush
{
    public sealed class LeagueButton : Button
    {
        internal LeagueUI owner;
        internal string hint;
        internal Vector2 origin;
        internal LeaguePlate face;
        bool hover, down, selected;
        float lift;

        public override void OnPointerEnter(PointerEventData data)
        {
            base.OnPointerEnter(data);
            hover = true;
            owner.ShowHint(this);
        }

        public override void OnPointerExit(PointerEventData data)
        {
            base.OnPointerExit(data);
            hover = false;
            owner.HideHint(this);
        }

        public override void OnPointerDown(PointerEventData data)
        {
            base.OnPointerDown(data);
            down = data.button == PointerEventData.InputButton.Left;
            owner.HideHint(this);
        }

        public override void OnPointerUp(PointerEventData data)
        {
            base.OnPointerUp(data);
            down = false;
        }

        public override void OnSelect(BaseEventData data)
        {
            base.OnSelect(data);
            selected = true;
        }

        public override void OnDeselect(BaseEventData data)
        {
            base.OnDeselect(data);
            selected = false;
        }

        public override void OnSubmit(BaseEventData data)
        {
            if (LeagueUI.Blocked) base.OnSubmit(data);
        }

        protected override void OnDisable()
        {
            hover = down = selected = false;
            if (owner) owner.HideHint(this);
            base.OnDisable();
        }

        void Update()
        {
            float target = !IsInteractable() ? 0 : down && hover ? -1 : hover || selected ? 1 : 0;
            float next = Mathf.MoveTowards(lift, target, Time.unscaledDeltaTime / (down ? .07f : .12f));
            if (Mathf.Approximately(next, lift)) return;
            lift = next;
            face.highlight = lift * .2f;
            face.SetVerticesDirty();
            float movement = owner.ReducedMotion ? 0 : lift;
            face.rectTransform.anchoredPosition = origin + Vector2.up * (3 * movement);
            face.rectTransform.localScale = Vector3.one * (1 + movement * .017f);
        }
    }
}
