using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01.Demo
{
    /// <summary>UI-02 demo: the full HUD with Studio IDE, Shop and the release modal on demo data.
    /// Menu: Indie Founder 3D / UI-02 / Create Screens Demo Scene. Does not touch the game save.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class UI02DemoScreen : MonoBehaviour
    {
        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            Build(root, gameObject);
        }

        public static IFMainHud Build(VisualElement root, GameObject host = null)
        {
            IFTheme.Apply(root);
            var w = new DemoWallet();
            var hud = new IFMainHud();
            root.Add(hud);

            var presenter = new HudPresenter();
            hud.ResourceBar.Bind(presenter);
            hud.ResourceBar.ReducedMotion = IFQuality.ReducedMotion;
            if (host != null) host.AddComponent<HudBinder>().Bind(w.Hud, hud.ResourceBar);
            else { presenter.Push(w.Hud.Read()); w.Hud.Changed += () => presenter.Push(w.Hud.Read()); }

            hud.SetProfile(new StudioProfile("Mighthawk Studios (Demo)", 4, 2450, 3000));
            hud.SetGoals(new[]
            {
                new GoalItem("first", "Publish your first game", 1, 1),
                new GoalItem("fans", "Reach 5,000 fans", 2340, 5000),
                new GoalItem("hire", "Hire your first employee", 0, 1),
            });
            var project = new ActiveProject("Pixel Valley", "Simulation", "PC, Mobile", ProjectPhase.Development, 0.62f, 8280);
            hud.SetActiveProject(project);

            var ide = new DemoStudioIdeService(w);
            hud.RegisterApp(FounderApp.StudioIde, () =>
            {
                var win = new IFStudioIdeWindow(ide);
                win.Started += d => { hud.Toasts.Show("Development started: " + d.Name.Trim(), ToastKind.Success); hud.Navigation.Close(); };
                return win;
            });
            var shop = new DemoShopService(w);
            hud.RegisterApp(FounderApp.Shop, () =>
            {
                var win = new IFShopWindow(shop) { ModalHost = () => hud.ModalLayer };
                win.Purchased += it => hud.Toasts.Show(it.Name + " placed in your studio", ToastKind.Success);
                win.Failed += e => hud.Toasts.Show(e, ToastKind.Error);
                return win;
            });
            hud.Navigation.SetAvailability(FounderApp.Company, AppAvailability.Locked, "Lv. 10");
            hud.Navigation.Get(FounderApp.Inbox).Badge = 1;
            hud.Dock.RefreshAll();

            // Project card CTA → simulated release (demo).
            var release = new IFReleaseModal();
            hud.Project.Cta.Activated += () =>
            {
                release.Set(new ReleaseResult("Pixel Valley", 8.6f, 5240, 20960, 3420, 66, 78));
                hud.ShowModal(release);
            };
            release.Continued += () =>
            {
                w.Cash += 20960; w.Fans += 3420; w.Reputation = 78; w.Changed();
                hud.SetActiveProject(new ActiveProject("Pixel Valley", "Simulation", "PC, Mobile", ProjectPhase.Released, 1, 0));
            };

            hud.ShowMentor("Welcome to your studio! Open the Studio IDE to plan your next game.");
            hud.Mentor.RegisterCallback<ClickEvent>(_ => hud.HideMentor());
            return hud;
        }
    }
}
