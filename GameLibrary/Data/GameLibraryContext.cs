using GameLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace GameLibrary.Data
{
    public class GameLibraryContext : DbContext
    {
        public GameLibraryContext(DbContextOptions<GameLibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Game> Games => Set<Game>();
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<Developer> Developers => Set<Developer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "RPG" },
                new Genre { Id = 2, Name = "Action" },
                new Genre { Id = 3, Name = "Strategy" },
                new Genre { Id = 4, Name = "Puzzle" },
                new Genre { Id = 5, Name = "Racing" },
                new Genre { Id = 6, Name = "Survival" },
                new Genre { Id = 7, Name = "Horror" },
                new Genre { Id = 8, Name = "Shooter" },
                new Genre { Id = 9, Name = "Sandbox" },
                new Genre { Id = 10, Name = "Battle Royale" },
                new Genre { Id = 11, Name = "Simulation" },
                new Genre { Id = 12, Name = "MOBA" },
                new Genre { Id = 13, Name = "Platformer" },
                new Genre { Id = 14, Name = "Card Strategy" }
            );

            modelBuilder.Entity<Developer>().HasData(
                new Developer { Id = 1, Name = "RobTop Games" },
                new Developer { Id = 2, Name = "Playground Games" },
                new Developer { Id = 3, Name = "Unknown Worlds Entertainment" },
                new Developer { Id = 4, Name = "Capcom" },
                new Developer { Id = 5, Name = "Gaijin Entertainment" },
                new Developer { Id = 6, Name = "Embark Studios" },
                new Developer { Id = 7, Name = "The Fun Pimps" },
                new Developer { Id = 8, Name = "Mojang Studios" },
                new Developer { Id = 9, Name = "Respawn Entertainment" },
                new Developer { Id = 10, Name = "PUBG Studios" },
                new Developer { Id = 11, Name = "Wube Software" },
                new Developer { Id = 12, Name = "Coffee Stain Studios" },
                new Developer { Id = 13, Name = "Paradox Development Studio" },
                new Developer { Id = 14, Name = "Saber Interactive" },
                new Developer { Id = 15, Name = "Arkane Studios" },
                new Developer { Id = 16, Name = "Supercell" },
                new Developer { Id = 17, Name = "Rockstar Games" },
                new Developer { Id = 18, Name = "Riot Games" },
                new Developer { Id = 19, Name = "Valve" },
                new Developer { Id = 20, Name = "Sandfall Interactive" },
                new Developer { Id = 21, Name = "4A Games" }
            );

            modelBuilder.Entity<Game>().HasData(
                new Game
                {
                    Id = 1,
                    Title = "Geometry Dash",
                    GenreId = 13,
                    DeveloperId = 1,
                    Platform = "PC / Mobile",
                    ReleaseYear = 2013,
                    Rating = 8.7,
                    Description = "Динамічний ритм-платформер, у якому гравець проходить складні рівні під музику, уникаючи пасток та перешкод. Гра відома високою складністю, швидким темпом і великою кількістю користувацьких рівнів."
                },
                new Game
                {
                    Id = 2,
                    Title = "Forza Horizon 3",
                    GenreId = 5,
                    DeveloperId = 2,
                    Platform = "PC / Xbox",
                    ReleaseYear = 2016,
                    Rating = 8.9,
                    Description = "Аркадний автосимулятор у відкритому світі, дія якого відбувається в Австралії. Гра поєднує велику кількість автомобілів, фестивальну атмосферу, перегони різних типів та вільне дослідження карти."
                },
                new Game
                {
                    Id = 3,
                    Title = "Forza Horizon 4",
                    GenreId = 5,
                    DeveloperId = 2,
                    Platform = "PC / Xbox",
                    ReleaseYear = 2018,
                    Rating = 9.0,
                    Description = "Перегонова гра у відкритому світі, події якої розгортаються у Великій Британії. Особливістю є зміна пір року, яка впливає на дорожнє покриття, поведінку машин та доступні активності."
                },
                new Game
                {
                    Id = 4,
                    Title = "Forza Horizon 5",
                    GenreId = 5,
                    DeveloperId = 2,
                    Platform = "PC / Xbox",
                    ReleaseYear = 2021,
                    Rating = 9.1,
                    Description = "Великий перегоновий фестиваль у відкритому світі, розміщений у Мексиці. Гра пропонує різноманітні біоми, великий автопарк, події для соло-гри та мережеві активності з акцентом на свободу пересування."
                },
                new Game
                {
                    Id = 5,
                    Title = "Forza Horizon 6",
                    GenreId = 5,
                    DeveloperId = 2,
                    Platform = "PC / Xbox",
                    ReleaseYear = 2026,
                    Rating = 8.8,
                    Description = "Нова частина аркадної гоночної серії з відкритим світом, що продовжує формулу фестивальних перегонів, великого вибору автомобілів та вільного дослідження карти. У межах цього проєкту гра представлена як сучасний приклад розвитку серії."
                },
                new Game
                {
                    Id = 6,
                    Title = "Subnautica",
                    GenreId = 6,
                    DeveloperId = 3,
                    Platform = "PC / Console",
                    ReleaseYear = 2018,
                    Rating = 9.0,
                    Description = "Пригодницька survival-гра з дослідженням океанічної планети. Гравець збирає ресурси, створює обладнання, будує бази та поступово розкриває таємниці інопланетного світу."
                },
                new Game
                {
                    Id = 7,
                    Title = "Subnautica: Below Zero",
                    GenreId = 6,
                    DeveloperId = 3,
                    Platform = "PC / Console",
                    ReleaseYear = 2021,
                    Rating = 8.5,
                    Description = "Самостійне продовження Subnautica, де події розгортаються в полярному регіоні тієї ж планети. Гра робить більший акцент на сюжеті, виживанні в холодних умовах та дослідженні нових біомів."
                },
                new Game
                {
                    Id = 8,
                    Title = "Resident Evil",
                    GenreId = 7,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 1996,
                    Rating = 8.6,
                    Description = "Класична survival horror-гра, яка заклала основи жанру. Гравець досліджує моторошний маєток, розв'язує головоломки, економить ресурси та стикається з біологічними загрозами."
                },
                new Game
                {
                    Id = 9,
                    Title = "Resident Evil 2",
                    GenreId = 7,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 1998,
                    Rating = 8.8,
                    Description = "Продовження культової хорор-серії, де дія переноситься до зараженого Раккун-Сіті. Гра поєднує напружене виживання, дослідження локацій та історії кількох персонажів."
                },
                new Game
                {
                    Id = 10,
                    Title = "Resident Evil 3: Nemesis",
                    GenreId = 7,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 1999,
                    Rating = 8.4,
                    Description = "Survival horror з більш динамічним темпом, у якому героїня намагається вибратися з охопленого катастрофою міста. Головною загрозою стає переслідувач Nemesis, який постійно тисне на гравця."
                },
                new Game
                {
                    Id = 11,
                    Title = "Resident Evil Code: Veronica",
                    GenreId = 7,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 2000,
                    Rating = 8.2,
                    Description = "Частина серії, яка розширює сюжетну лінію про корпорацію Umbrella та долі знайомих персонажів. Гра зберігає класичну формулу виживання, головоломок та обмежених ресурсів."
                },
                new Game
                {
                    Id = 12,
                    Title = "Resident Evil 4",
                    GenreId = 2,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 2005,
                    Rating = 9.3,
                    Description = "Одна з найвпливовіших екшен-ігор від третьої особи, яка змінила напрям серії у бік більш активного бою. Гравець рятує заручницю, досліджуючи ворожі локації та борючись із зараженими ворогами."
                },
                new Game
                {
                    Id = 13,
                    Title = "Resident Evil 5",
                    GenreId = 2,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 2009,
                    Rating = 7.9,
                    Description = "Більш екшен-орієнтована частина серії, що розвиває тему біологічної зброї на новому континенті. Гра відома кооперативним проходженням, великою кількістю перестрілок і напруженими битвами з босами."
                },
                new Game
                {
                    Id = 14,
                    Title = "Resident Evil 6",
                    GenreId = 2,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 2012,
                    Rating = 7.2,
                    Description = "Масштабна частина серії з кількома сюжетними кампаніями та великою кількістю персонажів. Гра робить ставку на видовищний екшен, різні стилі проходження та глобальний масштаб подій."
                },
                new Game
                {
                    Id = 15,
                    Title = "Resident Evil 7: Biohazard",
                    GenreId = 7,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 2017,
                    Rating = 8.9,
                    Description = "Повернення серії до атмосфери жаху та ізоляції, цього разу з видом від першої особи. Гравець опиняється в занедбаному будинку та поступово відкриває моторошну історію родини Бейкерів."
                },
                new Game
                {
                    Id = 16,
                    Title = "Resident Evil Village",
                    GenreId = 7,
                    DeveloperId = 4,
                    Platform = "PC / Console",
                    ReleaseYear = 2021,
                    Rating = 8.8,
                    Description = "Продовження подій Resident Evil 7, що поєднує horror, екшен і дослідження напіввідкритих локацій. Гра вирізняється яскравими антагоністами, різноманітними зонами та більш масштабною постановкою."
                },
                new Game
                {
                    Id = 17,
                    Title = "War Thunder",
                    GenreId = 11,
                    DeveloperId = 5,
                    Platform = "PC / Console",
                    ReleaseYear = 2013,
                    Rating = 8.1,
                    Description = "Військова онлайн-гра, присвячена техніці різних епох і держав. Гравці беруть участь у боях на літаках, танках і кораблях, комбінуючи тактику, знання техніки та командну взаємодію."
                },
                new Game
                {
                    Id = 18,
                    Title = "ARC Raiders",
                    GenreId = 8,
                    DeveloperId = 6,
                    Platform = "PC / Console",
                    ReleaseYear = 2025,
                    Rating = 8.0,
                    Description = "Мультиплеєрний шутер з акцентом на виживання, дослідження небезпечних зон і зіткнення з механізованими загрозами. Гра поєднує напружені сутички, збір спорядження та ризик втрати ресурсів."
                },
                new Game
                {
                    Id = 19,
                    Title = "7 Days to Die",
                    GenreId = 6,
                    DeveloperId = 7,
                    Platform = "PC / Console",
                    ReleaseYear = 2013,
                    Rating = 8.2,
                    Description = "Поєднання survival, sandbox і tower defense у постапокаліптичному світі з зомбі. Гравець збирає ресурси, будує укріплення, створює спорядження та готується до регулярних хвиль ворогів."
                },
                new Game
                {
                    Id = 20,
                    Title = "Minecraft",
                    GenreId = 9,
                    DeveloperId = 8,
                    Platform = "PC / Console / Mobile",
                    ReleaseYear = 2011,
                    Rating = 9.4,
                    Description = "Легендарна sandbox-гра, що надає гравцеві практично необмежену свободу для будівництва, виживання, дослідження та творчості. Вона стала однією з найпопулярніших ігор завдяки простоті, глибині та підтримці спільноти."
                },
                new Game
                {
                    Id = 21,
                    Title = "Apex Legends",
                    GenreId = 10,
                    DeveloperId = 9,
                    Platform = "PC / Console",
                    ReleaseYear = 2019,
                    Rating = 8.5,
                    Description = "Командний battle royale-шутер з героями, кожен з яких має власні здібності та стиль гри. Висока динаміка, мобільність та акцент на взаємодії в загоні роблять матчі дуже напруженими."
                },
                new Game
                {
                    Id = 22,
                    Title = "PUBG: BATTLEGROUNDS",
                    GenreId = 10,
                    DeveloperId = 10,
                    Platform = "PC / Console",
                    ReleaseYear = 2017,
                    Rating = 8.0,
                    Description = "Одна з найвідоміших battle royale-ігор, яка зробила популярним жанр масових виживальних матчів. Гравці висаджуються на карту, шукають спорядження та борються за виживання до останнього."
                },
                new Game
                {
                    Id = 23,
                    Title = "Factorio",
                    GenreId = 3,
                    DeveloperId = 11,
                    Platform = "PC",
                    ReleaseYear = 2020,
                    Rating = 9.3,
                    Description = "Стратегія та симулятор автоматизації, де гравець створює величезні виробничі ланцюги, оптимізує логістику та розвиває індустріальну базу на чужій планеті. Гра відома своєю глибиною та складністю."
                },
                new Game
                {
                    Id = 24,
                    Title = "Satisfactory",
                    GenreId = 11,
                    DeveloperId = 12,
                    Platform = "PC",
                    ReleaseYear = 2024,
                    Rating = 9.0,
                    Description = "Тривимірний симулятор автоматизації та будівництва фабрик у відкритому світі. Гра пропонує дослідження планети, налаштування складних виробничих ліній і поступове масштабування індустріальної системи."
                },
                new Game
                {
                    Id = 25,
                    Title = "Hearts of Iron IV",
                    GenreId = 3,
                    DeveloperId = 13,
                    Platform = "PC",
                    ReleaseYear = 2016,
                    Rating = 8.8,
                    Description = "Глобальна стратегія про Другу світову війну, де гравець керує державою, економікою, армією, дипломатією та виробництвом. Гра відома складними системами управління та великою кількістю історичних сценаріїв."
                },
                new Game
                {
                    Id = 26,
                    Title = "SnowRunner",
                    GenreId = 11,
                    DeveloperId = 14,
                    Platform = "PC / Console",
                    ReleaseYear = 2020,
                    Rating = 8.6,
                    Description = "Позашляховий симулятор перевезень, у якому гравець доставляє вантажі через важкопрохідну місцевість. Основу геймплею становлять складний рельєф, фізика транспорту та планування маршруту."
                },
                new Game
                {
                    Id = 27,
                    Title = "MudRunner",
                    GenreId = 11,
                    DeveloperId = 14,
                    Platform = "PC / Console",
                    ReleaseYear = 2017,
                    Rating = 8.1,
                    Description = "Хардкорний симулятор бездоріжжя, зосереджений на керуванні важкою технікою в екстремальних умовах. Гравець долає болото, ріки та лісові маршрути, враховуючи особливості місцевості й техніки."
                },
                new Game
                {
                    Id = 28,
                    Title = "Dishonored",
                    GenreId = 2,
                    DeveloperId = 15,
                    Platform = "PC / Console",
                    ReleaseYear = 2012,
                    Rating = 9.0,
                    Description = "Стелс-екшен від першої особи з елементами immersive sim, де гравець може проходити місії різними способами. Гра поєднує магічні здібності, нелінійні рівні та сильну атмосферу альтернативного міста."
                },
                new Game
                {
                    Id = 29,
                    Title = "Dishonored 2",
                    GenreId = 2,
                    DeveloperId = 15,
                    Platform = "PC / Console",
                    ReleaseYear = 2016,
                    Rating = 8.8,
                    Description = "Продовження Dishonored, яке розвиває ідеї першої частини, додає нові здібності та ще більш варіативні рівні. Гра робить акцент на свободі вибору стилю проходження і ретельно продуманому дизайні місій."
                },
                new Game
                {
                    Id = 30,
                    Title = "Clash Royale",
                    GenreId = 14,
                    DeveloperId = 16,
                    Platform = "Mobile",
                    ReleaseYear = 2016,
                    Rating = 8.0,
                    Description = "Мобільна стратегічна гра в реальному часі, яка поєднує колекціонування карт, керування еліксиром та короткі PvP-матчі. Гравцю потрібно грамотно вибудовувати колоду та реагувати на дії суперника."
                },
                new Game
                {
                    Id = 31,
                    Title = "Clash of Clans",
                    GenreId = 11,
                    DeveloperId = 16,
                    Platform = "Mobile",
                    ReleaseYear = 2012,
                    Rating = 8.2,
                    Description = "Популярна мобільна стратегія з будівництвом бази, розвитком війська та рейдами на поселення інших гравців. Гра робить акцент на довгостроковому прогресі, прокачуванні та участі у кланових війнах."
                },
                new Game
                {
                    Id = 32,
                    Title = "Red Dead Redemption 2",
                    GenreId = 2,
                    DeveloperId = 17,
                    Platform = "PC / Console",
                    ReleaseYear = 2018,
                    Rating = 9.7,
                    Description = "Велика сюжетна пригодницька гра у відкритому світі про життя банди на Дикому Заході. Проєкт вирізняється глибокою атмосферою, продуманими персонажами, реалістичним світом та великою кількістю побічних активностей."
                },
                new Game
                {
                    Id = 33,
                    Title = "Grand Theft Auto V",
                    GenreId = 2,
                    DeveloperId = 17,
                    Platform = "PC / Console",
                    ReleaseYear = 2013,
                    Rating = 9.5,
                    Description = "Культовий кримінальний екшен у відкритому світі з трьома головними героями та великою кількістю місій. Гра поєднує сюжетну кампанію, дослідження міста, транспорт, стрілянину та численні розваги у відкритому світі."
                },
                new Game
                {
                    Id = 34,
                    Title = "League of Legends",
                    GenreId = 12,
                    DeveloperId = 18,
                    Platform = "PC",
                    ReleaseYear = 2009,
                    Rating = 8.7,
                    Description = "Одна з найвідоміших MOBA-ігор, де дві команди змагаються за контроль карти та знищення бази суперника. Гра побудована на взаємодії ролей, знанні чемпіонів, командних боях і стратегічному мисленні."
                },
                new Game
                {
                    Id = 35,
                    Title = "Dota 2",
                    GenreId = 12,
                    DeveloperId = 19,
                    Platform = "PC",
                    ReleaseYear = 2013,
                    Rating = 8.9,
                    Description = "Складна командна MOBA з великою глибиною механік, високим порогом входу та серйозним кіберспортивним значенням. Успіх залежить від координації команди, таймінгів, предметів та контролю карти."
                },
                new Game
                {
                    Id = 36,
                    Title = "Clair Obscur: Expedition 33",
                    GenreId = 1,
                    DeveloperId = 20,
                    Platform = "PC / Console",
                    ReleaseYear = 2025,
                    Rating = 9.1,
                    Description = "Рольова гра з сильним художнім стилем і акцентом на сюжет, персонажів та атмосферу. Проєкт поєднує покрокові елементи, драматичну постановку та незвичний світ, побудований навколо загадкової загрози."
                },
                new Game
                {
                    Id = 37,
                    Title = "Metro Exodus",
                    GenreId = 8,
                    DeveloperId = 21,
                    Platform = "PC / Console",
                    ReleaseYear = 2019,
                    Rating = 9.0,
                    Description = "Постапокаліптичний шутер із сильним акцентом на атмосферу, виживання та подорож через небезпечний світ після ядерної катастрофи. Гра поєднує сюжетні місії, напіввідкриті локації та обмежені ресурси."
                }
            );
        }
    }
}