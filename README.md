# Indie Founder — UI-01 + UI-02 + UI-03 paketi

Mevcut Unity projesine (`Assets/IndieFounder/`) eklenecek bağımsız UI iş paketleri.
Proje erişilemediği için bulut ortamında geliştirildi. **Unity'de derlenmedi.**

- UI-01: design tokens, bileşen kütüphanesi, Resource Bar, Founder OS navigasyonu → `Docs/UI01_*.md`
- UI-02: ana HUD, Studio IDE, Shop, Game Released → `Docs/UI02_*.md`
- Kurulum: `Docs/UI01_IMPLEMENTATION_LOG.md` → "Kurulum (PC'de)". UI-02 demo: menü `Indie Founder 3D/UI-02/Create Screens Demo Scene`
- UI-03: Talent, Bank, Inbox, Company, Settings, ana menü → `Docs/UI03_*.md`
- Unity dışı testler: `cd DotnetHarness && dotnet test UI01.Harness.csproj` (86 test)
- Tip denetimi (Unity stub'larıyla): `cd DotnetHarness/StubCheck && dotnet build`
- Sıradaki adım: `Docs/UI04_HANDOVER.md` (önce PC'de entegrasyon)
