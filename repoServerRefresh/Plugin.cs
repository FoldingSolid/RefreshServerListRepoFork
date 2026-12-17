using BepInEx;
using MenuLib;
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace repoServerRefresh
{
    [BepInPlugin("Textured.ServerRefreshMod", "RepoServerRefreshFork", "1.0.101")]
    [BepInDependency("nickklmao.menulib")]
    public sealed class Loader : BaseUnityPlugin
    {
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        private const float TimeoutSeconds = 30f;
        private static readonly Type Page = typeof(MenuPageServerList);
        private static readonly MethodInfo Fetch = Page.GetMethod("GetServerList", PrivateInstance, null, Type.EmptyTypes, null);
        private static readonly FieldInfo Received = Page.GetField("receivedList", PrivateInstance);
        private static readonly FieldInfo Busy = Page.GetField("searchInProgress", PrivateInstance);
        private static readonly FieldInfo Search = Page.GetField("searchString", PrivateInstance);
        private static readonly FieldInfo Rooms = Page.GetField("roomList", PrivateInstance);
        private static readonly FieldInfo Filtered = Page.GetField("roomListSearched", PrivateInstance);
        private static readonly FieldInfo PageSize = Page.GetField("pageRooms", PrivateInstance);
        private static readonly FieldInfo CurrentPage = Page.GetField("pageCurrent", PrivateInstance);
        private MenuPageServerList refreshing;

        private void Awake()
        {
            if (Fetch?.ReturnType != typeof(IEnumerator) || Received?.FieldType != typeof(bool) ||
                Busy?.FieldType != typeof(bool) || Search?.FieldType != typeof(string) ||
                Rooms == null || !typeof(IList).IsAssignableFrom(Rooms.FieldType) ||
                Filtered == null || !typeof(IList).IsAssignableFrom(Filtered.FieldType) ||
                PageSize?.FieldType != typeof(int) || CurrentPage?.FieldType != typeof(int))
            {
                Logger.LogError("Server browser API changed. Refresh button unavailable.");
                return;
            }

            MenuAPI.AddElementToServerListMenu(parent =>
                MenuAPI.CreateREPOButton("Refresh Servers", () => RequestRefresh(parent), parent, Vector2.zero));
            Logger.LogInfo("RepoServerRefreshFork loaded.");
        }

        private void RequestRefresh(Transform parent)
        {
            if (!parent || refreshing) return;
            var page = parent.GetComponentInParent<MenuPageServerList>();
            if (!page) page = UnityEngine.Object.FindFirstObjectByType<MenuPageServerList>();
            if (!page || !page.isActiveAndEnabled || !page.serverElementParent || !page.loadingGraphics)
                return;

            // The initial fetch and search both own the list until they finish.
            if (!(bool)Received.GetValue(page) || (bool)Busy.GetValue(page)) return;

            refreshing = page;
            StartCoroutine(Refresh(page));
        }

        private IEnumerator Refresh(MenuPageServerList page)
        {
            var query = (string)Search.GetValue(page) ?? string.Empty;
            IEnumerator request = null;
            bool started = false;
            bool complete = false;
            try
            {
                // Vanilla navigation checks this flag before starting a page transition.
                Busy.SetValue(page, true);
                yield return null;
                if (!page || !page.isActiveAndEnabled) yield break;

                // receivedList becomes true before the initial row animation finishes.
                // Avoid modifying a collection still being enumerated by the game.
                {
                    int size = (int)PageSize.GetValue(page);
                    var rows = (IList)(query.Length == 0 ? Rooms : Filtered).GetValue(page);
                    int remaining = rows.Count - size * (int)CurrentPage.GetValue(page);
                    int expected = Mathf.Clamp(remaining, 0, size);
                    float until = Time.realtimeSinceStartup + 3f;
                    while (page && page.isActiveAndEnabled && page.serverElementParent.childCount < expected)
                    {
                        if (Time.realtimeSinceStartup >= until)
                        {
                            Logger.LogWarning("Server list still changing. Try refreshing again.");
                            yield break;
                        }
                        yield return null;
                    }
                    // The game yields for 0.1 seconds after creating each row.
                    yield return new WaitForSecondsRealtime(0.12f);
                }
                if (!page || !page.isActiveAndEnabled) yield break;

                request = (IEnumerator)Fetch.Invoke(page, null);
                started = true;
                Received.SetValue(page, false);
                page.loadingGraphics.Reset();
                foreach (Transform row in page.serverElementParent)
                    Destroy(row.gameObject);

                // OnRoomListUpdate replaces the old data. GetServerList creates the rows.
                float deadline = Time.realtimeSinceStartup + TimeoutSeconds;
                while (page && page.isActiveAndEnabled)
                {
                    if (Time.realtimeSinceStartup >= deadline)
                    {
                        Logger.LogWarning("Server refresh timed out. Restoring the previous list.");
                        yield break;
                    }
                    if (!request.MoveNext())
                    {
                        complete = (bool)Received.GetValue(page);
                        break;
                    }
                    yield return request.Current;
                }
            }
            finally
            {
                refreshing = null;
                if (page)
                {
                    Busy.SetValue(page, false);
                    if (started && !complete) Received.SetValue(page, true);
                    if (started && page.isActiveAndEnabled && (!complete || query.Length > 0))
                        page.SetSearch(query);
                }
                (request as IDisposable)?.Dispose();
            }
        }
    }
}
