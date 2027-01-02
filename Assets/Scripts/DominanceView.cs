using UnityEngine;
using UnityEngine.UI;

public sealed class DominanceView
{
    readonly RectTransform left, right;
    readonly Text playerCount, enemyCount, playerShare, enemyShare;
    const float Duration = .3f;
    Vector2 start, current, target;
    Vector2 initialScale;
    float elapsed;
    int lastPlayer = -1, lastEnemy = -1, lastPercent = -1;

    public DominanceView(Transform hud, SimulationWorldFactory world)
    {
        var panel = Shape(hud, "Population", VisualTokens.Panel, UISprites.Rounded(16));
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, 1);
        panel.anchoredPosition = new Vector2(0, -16);
        panel.sizeDelta = new Vector2(500, 84);
        panel.localScale = Vector3.one * .9f;

        Text Label(string name, string text, float x, float width, int size, Color tint, TextAnchor align)
        {
            var label = UiFactory.CreateLabel(panel, text, size, FontStyle.Bold, tint, align, name, false);
            label.rectTransform.sizeDelta = new Vector2(width, 40);
            label.rectTransform.anchoredPosition = new Vector2(x, 12);
            return label;
        }

        Label("PlayerName", "Игрок", -175, 62, 16, VisualTokens.Ally, TextAnchor.MiddleLeft);
        Label("EnemyName", "Враг", 175, 62, 16, VisualTokens.Rival, TextAnchor.MiddleRight);
        playerCount = Label("PlayerCount", "", -107, 92, 26, Color.white, TextAnchor.MiddleLeft);
        enemyCount = Label("EnemyCount", "", 107, 92, 26, Color.white, TextAnchor.MiddleRight);
        playerShare = Label("PlayerShare", "", -34, 60, 19, VisualTokens.Ally, TextAnchor.MiddleRight);
        enemyShare = Label("EnemyShare", "", 34, 60, 19, VisualTokens.Rival, TextAnchor.MiddleLeft);

        if (world != null)
        {
            for (int i = 0; i < 2; i++)
            {
                var cell = Shape(panel, "Cell", Color.white, world.CellSprites[i == 0 ? "player" : "enemy"]);
                cell.sizeDelta = new Vector2(36, 36);
                cell.anchoredPosition = new Vector2(i == 0 ? -225 : 225, 12);
                var tint = Color.Lerp(i == 0 ? VisualTokens.Ally : VisualTokens.Rival, Color.white, .6f);
                Shape(cell, "Core", tint, world.CoreSprite).sizeDelta = new Vector2(18, 18);
            }
        }

        var pill = UISprites.Rounded(6);
        var track = Shape(panel, "Track", VisualTokens.Surface, pill);
        track.sizeDelta = new Vector2(460, 12);
        track.anchoredPosition = new Vector2(0, -19);
        left = Shape(track, "Player", VisualTokens.Ally, pill);
        right = Shape(track, "Enemy", VisualTokens.Rival, pill);
        UiFactory.StretchFull(left);
        UiFactory.StretchFull(right);
        Show(0, 0);
    }

    public void Show(int player, int enemy)
    {
        start = current = target = new Vector2(player, enemy);
        initialScale = Vector2.one;
        elapsed = Duration;
        Render(1);
    }

    public void Tick(int player, int enemy, float deltaTime)
    {
        if (target.x != player || target.y != enemy)
        {
            start = current;
            initialScale = new Vector2(playerCount.rectTransform.localScale.x, enemyCount.rectTransform.localScale.x);
            target = new Vector2(player, enemy);
            elapsed = 0;
        }
        if (elapsed >= Duration) return;
        elapsed = Mathf.Min(Duration, elapsed + deltaTime);
        float t = elapsed / Duration;
        float blend = 1 - (1 - t) * (1 - t);
        current = t >= 1 ? target : Vector2.Lerp(start, target, blend);
        Render(blend);
    }

    void Render(float blend)
    {
        int player = current.x > 0 ? Mathf.Max(1, Mathf.RoundToInt(current.x)) : 0;
        int enemy = current.y > 0 ? Mathf.Max(1, Mathf.RoundToInt(current.y)) : 0;
        float total = current.x + current.y;
        float fraction = total > 0 ? current.x / total : 0;
        float coverage = target == Vector2.zero ? 1 - blend : 1;
        left.anchorMax = new Vector2(fraction * coverage, 1);
        right.anchorMin = new Vector2(1 - coverage + fraction * coverage, 0);
        float pulse = .08f * 4 * blend * (1 - blend);
        float Scale(float from, bool changed) => Mathf.Lerp(from, 1, blend) + (changed ? pulse * Mathf.Clamp01((1.08f - from) / .08f) : 0);
        playerCount.rectTransform.localScale = Vector3.one * Scale(initialScale.x, start.x != target.x);
        enemyCount.rectTransform.localScale = Vector3.one * Scale(initialScale.y, start.y != target.y);
        int percent = Mathf.RoundToInt(fraction * 100);
        if (player == lastPlayer && enemy == lastEnemy && percent == lastPercent) return;
        if (player != lastPlayer) playerCount.text = player.ToString();
        if (enemy != lastEnemy) enemyCount.text = enemy.ToString();
        lastPlayer = player;
        lastEnemy = enemy;
        lastPercent = percent;
        playerShare.text = Share(player, enemy, percent);
        enemyShare.text = Share(enemy, player, 100 - percent);
    }

    static string Share(int count, int other, int percent)
    {
        if (count == 0 && other == 0) return "—";
        if (count > 0 && percent == 0) return "<1%";
        if (other > 0 && percent == 100) return ">99%";
        return percent + "%";
    }

    static RectTransform Shape(Transform parent, string name, Color color, Sprite sprite)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.raycastTarget = false;
        image.color = color;
        image.sprite = sprite;
        if (sprite.border != Vector4.zero) image.type = Image.Type.Sliced;
        return image.rectTransform;
    }
}
