using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Echoes
{

    // Butang dengan kesan sorotan
    public class FancyButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler, IPointerClickHandler, ISubmitHandler
    {
        public Image bg; public Text label; public Sprite normal, hot; bool on; float k;
        public void OnPointerEnter(PointerEventData e) { if (GetComponent<Selectable>().interactable) EventSystem.current.SetSelectedGameObject(gameObject); }
        public void OnSelect(BaseEventData e) { on = true; AudioHub.Play("ui_move", .8f, 0); }
        public void OnDeselect(BaseEventData e) { on = false; }
        public void OnPointerClick(PointerEventData e) { AudioHub.Play("ui_ok", .8f, 0); }
        public void OnSubmit(BaseEventData e) { AudioHub.Play("ui_ok", .8f, 0); }
        void OnDisable() { on = false; k = 0; }
        void Update() { k = Mathf.MoveTowards(k, on ? 1 : 0, Time.unscaledDeltaTime * 7); bg.sprite = k > .4f ? hot : normal; bool en = GetComponent<Selectable>().interactable; label.color = en ? Color.Lerp(new Color(.8f, .76f, .9f), new Color(1, .9f, .62f), k) : new Color(.5f, .48f, .6f, .45f); transform.localScale = Vector3.one * (1 + .045f * k * k * (3 - 2 * k)); }
    }
}
