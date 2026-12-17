using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Prototype core loop: type the translation of the shown word (SK↔EN),
/// the player hops one platform up, the camera slowly rises.
/// Fall below the camera edge and you die.
/// </summary>
public class TypingGameController : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";
    private const string DirectionKey = "Direction";
    private const float ShakeDuration = 0.2f;
    private const float ShakeAngle = 1.5f;
    private const float PlatformSpacing = 3.5f;
    private const float HintRevealDuration = 1.5f;
    private static readonly Color LevelColor = new Color(0.5f, 0.8f, 1f);

    [System.Serializable]
    private struct WordPair
    {
        public string sk;
        public string en;

        public WordPair(string sk, string en)
        {
            this.sk = sk;
            this.en = en;
        }
    }

    private static readonly WordPair[] WordsA1 =
    {
        new WordPair("ma\u010dka", "cat"),
        new WordPair("pes", "dog"),
        new WordPair("dom", "house"),
        new WordPair("voda", "water"),
        new WordPair("chlieb", "bread"),
        new WordPair("kniha", "book"),
        new WordPair("strom", "tree"),
        new WordPair("slnko", "sun"),
        new WordPair("mesto", "city"),
        new WordPair("priate\u013e", "friend"),
        new WordPair("rodina", "family"),
        new WordPair("matka", "mother"),
        new WordPair("otec", "father"),
        new WordPair("brat", "brother"),
        new WordPair("sestra", "sister"),
        new WordPair("babi\u010dka", "grandmother"),
        new WordPair("dedko", "grandfather"),
        new WordPair("die\u0165a", "child"),
        new WordPair("mu\u017e", "man"),
        new WordPair("\u017eena", "woman"),
        new WordPair("chlapec", "boy"),
        new WordPair("diev\u010da", "girl"),
        new WordPair("u\u010dite\u013e", "teacher"),
        new WordPair("lek\u00e1r", "doctor"),
        new WordPair("\u0161tudent", "student"),
        new WordPair("pr\u00e1ca", "work"),
        new WordPair("\u0161kola", "school"),
        new WordPair("ulica", "street"),
        new WordPair("svet", "world"),
        new WordPair("more", "sea"),
        new WordPair("hora", "mountain"),
        new WordPair("kvet", "flower"),
        new WordPair("zviera", "animal"),
        new WordPair("vt\u00e1k", "bird"),
        new WordPair("ryba", "fish"),
        new WordPair("k\u00f4\u0148", "horse"),
        new WordPair("krava", "cow"),
        new WordPair("ovca", "sheep"),
        new WordPair("my\u0161", "mouse"),
        new WordPair("medve\u010f", "bear"),
        new WordPair("kura", "chicken"),
        new WordPair("z\u00e1hrada", "garden"),
        new WordPair("hodiny", "clock"),
        new WordPair("ovocie", "fruit"),
        new WordPair("jablko", "apple"),
        new WordPair("hru\u0161ka", "pear"),
        new WordPair("ban\u00e1n", "banana"),
        new WordPair("pomaran\u010d", "orange"),
        new WordPair("zemiak", "potato"),
        new WordPair("paradajka", "tomato"),
        new WordPair("mrkva", "carrot"),
        new WordPair("polievka", "soup"),
        new WordPair("maslo", "butter"),
        new WordPair("syr", "cheese"),
        new WordPair("mlieko", "milk"),
        new WordPair("vajce", "egg"),
        new WordPair("cukor", "sugar"),
        new WordPair("so\u013e", "salt"),
        new WordPair("k\u00e1va", "coffee"),
        new WordPair("\u010daj", "tea"),
        new WordPair("d\u017e\u00fas", "juice"),
        new WordPair("obed", "lunch"),
        new WordPair("ve\u010dera", "dinner"),
        new WordPair("ra\u0148ajky", "breakfast"),
        new WordPair("obchod", "shop"),
        new WordPair("peniaze", "money"),
        new WordPair("auto", "car"),
        new WordPair("vlak", "train"),
        new WordPair("autobus", "bus"),
        new WordPair("mapa", "map"),
        new WordPair("k\u013e\u00fa\u010d", "key"),
        new WordPair("dvere", "door"),
        new WordPair("okno", "window"),
        new WordPair("st\u00f4l", "table"),
        new WordPair("stoli\u010dka", "chair"),
        new WordPair("poste\u013e", "bed"),
        new WordPair("izba", "room"),
        new WordPair("kuchy\u0148a", "kitchen"),
        new WordPair("k\u00fape\u013e\u0148a", "bathroom"),
        new WordPair("telef\u00f3n", "phone"),
        new WordPair("po\u010d\u00edta\u010d", "computer"),
        new WordPair("ta\u0161ka", "bag"),
        new WordPair("top\u00e1nka", "shoe"),
        new WordPair("ko\u0161e\u013ea", "shirt"),
        new WordPair("nohavice", "trousers"),
        new WordPair("\u0161aty", "dress"),
        new WordPair("klob\u00fak", "hat"),
        new WordPair("papier", "paper"),
        new WordPair("pero", "pen"),
        new WordPair("ceruzka", "pencil"),
        new WordPair("\u010das", "time"),
        new WordPair("de\u0148", "day"),
        new WordPair("noc", "night"),
        new WordPair("r\u00e1no", "morning"),
        new WordPair("ve\u010der", "evening"),
        new WordPair("t\u00fd\u017ede\u0148", "week"),
        new WordPair("mesiac", "month"),
        new WordPair("rok", "year"),
        new WordPair("leto", "summer"),
        new WordPair("zima", "winter"),
        new WordPair("jar", "spring"),
        new WordPair("po\u010dasie", "weather"),
        new WordPair("d\u00e1\u017e\u010f", "rain"),
        new WordPair("sneh", "snow"),
        new WordPair("vietor", "wind"),
        new WordPair("telo", "body"),
        new WordPair("ruka", "hand"),
        new WordPair("noha", "leg"),
        new WordPair("hlava", "head"),
        new WordPair("oko", "eye"),
        new WordPair("ucho", "ear"),
        new WordPair("vlasy", "hair"),
        new WordPair("srdce", "heart"),
        new WordPair("prst", "finger"),
        new WordPair("koleno", "knee"),
        new WordPair("meno", "name"),
        new WordPair("\u017eivot", "life"),
        new WordPair("l\u00e1ska", "love"),
        new WordPair("hudba", "music"),
        new WordPair("piese\u0148", "song"),
        new WordPair("tanec", "dance"),
        new WordPair("film", "movie"),
        new WordPair("hra", "game"),
        new WordPair("\u0161port", "sport"),
        new WordPair("futbal", "football"),
        new WordPair("hokej", "hockey"),
        new WordPair("lopta", "ball"),
        new WordPair("ohe\u0148", "fire"),
        new WordPair("kame\u0148", "stone"),
        new WordPair("piesok", "sand"),
        new WordPair("drevo", "wood"),
        new WordPair("farba", "color"),
        new WordPair("\u010derven\u00fd", "red"),
        new WordPair("modr\u00fd", "blue"),
        new WordPair("zelen\u00fd", "green"),
        new WordPair("\u017elt\u00fd", "yellow"),
        new WordPair("\u010dierny", "black"),
        new WordPair("biely", "white"),
        new WordPair("hned\u00fd", "brown"),
        new WordPair("ve\u013ek\u00fd", "big"),
        new WordPair("mal\u00fd", "small"),
        new WordPair("nov\u00fd", "new"),
        new WordPair("star\u00fd", "old"),
        new WordPair("dobr\u00fd", "good"),
        new WordPair("zl\u00fd", "bad"),
        new WordPair("r\u00fdchly", "fast"),
        new WordPair("pomal\u00fd", "slow"),
        new WordPair("tepl\u00fd", "warm"),
        new WordPair("studen\u00fd", "cold"),
        new WordPair("hor\u00faci", "hot"),
        new WordPair("kr\u00e1sny", "beautiful"),
        new WordPair("\u0161\u0165astn\u00fd", "happy"),
        new WordPair("smutn\u00fd", "sad"),
        new WordPair("unaven\u00fd", "tired"),
        new WordPair("hladn\u00fd", "hungry"),
        new WordPair("zdrav\u00fd", "healthy"),
        new WordPair("chor\u00fd", "sick"),
        new WordPair("dlh\u00fd", "long"),
        new WordPair("kr\u00e1tky", "short"),
        new WordPair("vysok\u00fd", "tall"),
        new WordPair("\u010dist\u00fd", "clean"),
        new WordPair("\u0161pinav\u00fd", "dirty"),
        new WordPair("pln\u00fd", "full"),
        new WordPair("pr\u00e1zdny", "empty"),
        new WordPair("sladk\u00fd", "sweet"),
        new WordPair("ma\u0165", "have"),
        new WordPair("\u00eds\u0165", "go"),
        new WordPair("pr\u00eds\u0165", "come"),
        new WordPair("vidie\u0165", "see"),
        new WordPair("po\u010du\u0165", "hear"),
        new WordPair("hovori\u0165", "speak"),
        new WordPair("\u010d\u00edta\u0165", "read"),
        new WordPair("p\u00edsa\u0165", "write"),
        new WordPair("robi\u0165", "make"),
        new WordPair("da\u0165", "give"),
        new WordPair("vzia\u0165", "take"),
        new WordPair("jes\u0165", "eat"),
        new WordPair("pi\u0165", "drink"),
        new WordPair("spa\u0165", "sleep"),
        new WordPair("be\u017ea\u0165", "run"),
        new WordPair("chodi\u0165", "walk"),
        new WordPair("pl\u00e1va\u0165", "swim"),
        new WordPair("spieva\u0165", "sing"),
        new WordPair("k\u00fapi\u0165", "buy"),
        new WordPair("otvori\u0165", "open"),
        new WordPair("zavrie\u0165", "close"),
        new WordPair("za\u010da\u0165", "start"),
        new WordPair("h\u013eada\u0165", "look"),
        new WordPair("n\u00e1js\u0165", "find"),
        new WordPair("pom\u00f4c\u0165", "help"),
        new WordPair("vedie\u0165", "know"),
        new WordPair("chcie\u0165", "want"),
        new WordPair("musie\u0165", "must"),
        new WordPair("m\u00f4c\u0165", "can"),
        new WordPair("potrebova\u0165", "need"),
        new WordPair("zosta\u0165", "stay"),
        new WordPair("\u010daka\u0165", "wait"),
        new WordPair("vola\u0165", "call"),
        new WordPair("skon\u010di\u0165", "finish"),
        new WordPair("pondelok", "monday"),
        new WordPair("utorok", "tuesday"),
        new WordPair("streda", "wednesday"),
        new WordPair("\u0161tvrtok", "thursday"),
        new WordPair("piatok", "friday"),
        new WordPair("sobota", "saturday"),
        new WordPair("nede\u013ea", "sunday"),
        new WordPair("nos", "nose"),
        new WordPair("\u00fasta", "mouth"),
        new WordPair("zub", "tooth"),
        new WordPair("tv\u00e1r", "face"),
        new WordPair("prasa", "pig"),
        new WordPair("koza", "goat"),
        new WordPair("ka\u010dica", "duck"),
        new WordPair("v\u010dela", "bee"),
        new WordPair("slon", "elephant"),
        new WordPair("lev", "lion"),
        new WordPair("opica", "monkey"),
        new WordPair("zebra", "zebra"),
        new WordPair("\u017eaba", "frog"),
        new WordPair("\u010dokol\u00e1da", "chocolate"),
        new WordPair("kol\u00e1\u010d", "cake"),
        new WordPair("ry\u017ea", "rice"),
        new WordPair("m\u00e4so", "meat"),
        new WordPair("tanier", "plate"),
        new WordPair("ly\u017eica", "spoon"),
        new WordPair("vidli\u010dka", "fork"),
        new WordPair("n\u00f4\u017e", "knife"),
        new WordPair("\u0161\u00e1lka", "cup"),
        new WordPair("pono\u017eky", "socks"),
        new WordPair("sveter", "sweater"),
        new WordPair("bunda", "jacket"),
        new WordPair("mlad\u00fd", "young"),
        new WordPair("pekn\u00fd", "pretty"),
        new WordPair("prv\u00fd", "first"),
        new WordPair("druh\u00fd", "second"),
        new WordPair("slovo", "word"),
        new WordPair("miesto", "place"),
        new WordPair("r\u00e1dio", "radio"),
        new WordPair("v\u00edkend", "weekend"),
        new WordPair("narodeniny", "birthday"),
        new WordPair("dnes", "today"),
        new WordPair("zajtra", "tomorrow"),
        new WordPair("v\u010dera", "yesterday"),
        new WordPair("hra\u0165", "play"),
        new WordPair("kresli\u0165", "draw"),
        new WordPair("po\u010d\u00edta\u0165", "count"),
        new WordPair("umy\u0165", "wash"),
        new WordPair("b\u00fdva\u0165", "live"),
        new WordPair("cesta", "road"),
        new WordPair("hotel", "hotel"),
        new WordPair("zem", "earth"),
        new WordPair("siln\u00fd", "strong"),
        new WordPair("\u0165a\u017ek\u00fd", "heavy"),
        new WordPair("\u013eahk\u00fd", "light"),
        new WordPair("tvrd\u00fd", "hard"),
        new WordPair("m\u00e4kk\u00fd", "soft"),
        new WordPair("tich\u00fd", "quiet"),
    };

    private static readonly WordPair[] WordsA2 =
    {
        new WordPair("krajina", "country"),
        new WordPair("rieka", "river"),
        new WordPair("les", "forest"),
        new WordPair("tr\u00e1va", "grass"),
        new WordPair("list", "leaf"),
        new WordPair("vlk", "wolf"),
        new WordPair("l\u00ed\u0161ka", "fox"),
        new WordPair("strecha", "roof"),
        new WordPair("stena", "wall"),
        new WordPair("podlaha", "floor"),
        new WordPair("lampa", "lamp"),
        new WordPair("zrkadlo", "mirror"),
        new WordPair("obraz", "picture"),
        new WordPair("zelenina", "vegetable"),
        new WordPair("cibu\u013ea", "onion"),
        new WordPair("re\u0161taur\u00e1cia", "restaurant"),
        new WordPair("trh", "market"),
        new WordPair("cena", "price"),
        new WordPair("lietadlo", "plane"),
        new WordPair("bicykel", "bicycle"),
        new WordPair("most", "bridge"),
        new WordPair("n\u00e1dra\u017eie", "station"),
        new WordPair("letisko", "airport"),
        new WordPair("dovolenka", "holiday"),
        new WordPair("v\u00fdlet", "trip"),
        new WordPair("jese\u0148", "autumn"),
        new WordPair("oblak", "cloud"),
        new WordPair("obloha", "sky"),
        new WordPair("hviezda", "star"),
        new WordPair("rados\u0165", "joy"),
        new WordPair("strach", "fear"),
        new WordPair("n\u00e1dej", "hope"),
        new WordPair("pravda", "truth"),
        new WordPair("sila", "strength"),
        new WordPair("zdravie", "health"),
        new WordPair("choroba", "illness"),
        new WordPair("boles\u0165", "pain"),
        new WordPair("liek", "medicine"),
        new WordPair("nemocnica", "hospital"),
        new WordPair("divadlo", "theater"),
        new WordPair("sklo", "glass"),
        new WordPair("kov", "metal"),
        new WordPair("\u0161kared\u00fd", "ugly"),
        new WordPair("slab\u00fd", "weak"),
        new WordPair("sm\u00e4dn\u00fd", "thirsty"),
        new WordPair("drah\u00fd", "expensive"),
        new WordPair("lacn\u00fd", "cheap"),
        new WordPair("n\u00edzky", "low"),
        new WordPair("\u0161irok\u00fd", "wide"),
        new WordPair("\u00fazky", "narrow"),
        new WordPair("hlasn\u00fd", "loud"),
        new WordPair("slan\u00fd", "salty"),
        new WordPair("\u010derstv\u00fd", "fresh"),
        new WordPair("u\u010di\u0165", "teach"),
        new WordPair("\u0161tudova\u0165", "study"),
        new WordPair("veri\u0165", "believe"),
        new WordPair("posla\u0165", "send"),
        new WordPair("dosta\u0165", "get"),
        new WordPair("od\u00eds\u0165", "leave"),
        new WordPair("vr\u00e1ti\u0165", "return"),
        new WordPair("strati\u0165", "lose"),
        new WordPair("vyhra\u0165", "win"),
        new WordPair("preda\u0165", "sell"),
        new WordPair("myslie\u0165", "think"),
        new WordPair("dr\u017ea\u0165", "hold"),
        new WordPair("sused", "neighbor"),
        new WordPair("kuch\u00e1r", "cook"),
        new WordPair("\u0161of\u00e9r", "driver"),
        new WordPair("policajt", "policeman"),
        new WordPair("hasi\u010d", "firefighter"),
        new WordPair("spev\u00e1k", "singer"),
        new WordPair("herec", "actor"),
        new WordPair("poveda\u0165", "say"),
        new WordPair("rozumie\u0165", "understand"),
        new WordPair("pam\u00e4ta\u0165", "remember"),
        new WordPair("zabudn\u00fa\u0165", "forget"),
        new WordPair("opakova\u0165", "repeat"),
        new WordPair("vysvetli\u0165", "explain"),
        new WordPair("op\u00fdta\u0165", "ask"),
        new WordPair("odpoveda\u0165", "reply"),
        new WordPair("sk\u00fasi\u0165", "try"),
        new WordPair("vybra\u0165", "choose"),
        new WordPair("opravi\u0165", "repair"),
        new WordPair("upratova\u0165", "tidy"),
        new WordPair("vari\u0165", "boil"),
        new WordPair("piec\u0165", "bake"),
        new WordPair("kr\u00e1ja\u0165", "cut"),
        new WordPair("plati\u0165", "pay"),
        new WordPair("po\u017ei\u010da\u0165", "borrow"),
        new WordPair("min\u00fa\u0165", "spend"),
        new WordPair("cestova\u0165", "travel"),
        new WordPair("objedna\u0165", "order"),
        new WordPair("odpo\u010d\u00edva\u0165", "rest"),
        new WordPair("ly\u017eova\u0165", "ski"),
        new WordPair("kor\u010du\u013eova\u0165", "skate"),
        new WordPair("\u0161of\u00e9rova\u0165", "drive"),
        new WordPair("cvi\u010di\u0165", "exercise"),
        new WordPair("ma\u013eova\u0165", "paint"),
        new WordPair("pozera\u0165", "watch"),
        new WordPair("sledova\u0165", "follow"),
        new WordPair("po\u010d\u00fava\u0165", "listen"),
        new WordPair("diskutova\u0165", "discuss"),
        new WordPair("zmeni\u0165", "alter"),
        new WordPair("uk\u00e1za\u0165", "show"),
        new WordPair("schova\u0165", "hide"),
        new WordPair("spadn\u00fa\u0165", "fall"),
        new WordPair("sko\u010di\u0165", "jump"),
        new WordPair("st\u00e1\u0165", "stand"),
        new WordPair("sedie\u0165", "sit"),
        new WordPair("le\u017ea\u0165", "lie"),
        new WordPair("c\u00edti\u0165", "feel"),
        new WordPair("plaka\u0165", "cry"),
        new WordPair("kri\u010da\u0165", "shout"),
        new WordPair("rozpr\u00e1va\u0165", "tell"),
        new WordPair("\u010fakova\u0165", "thank"),
        new WordPair("pripravi\u0165", "prepare"),
        new WordPair("zastavi\u0165", "stop"),
        new WordPair("nies\u0165", "carry"),
        new WordPair("\u0165aha\u0165", "pull"),
        new WordPair("tla\u010di\u0165", "push"),
        new WordPair("h\u00e1dza\u0165", "throw"),
        new WordPair("chyti\u0165", "catch"),
        new WordPair("udrie\u0165", "hit"),
        new WordPair("ch\u00fdba\u0165", "miss"),
        new WordPair("lieta\u0165", "fly"),
        new WordPair("prinies\u0165", "bring"),
        new WordPair("prelo\u017ei\u0165", "translate"),
        new WordPair("stla\u010di\u0165", "press"),
        new WordPair("oto\u010di\u0165", "turn"),
        new WordPair("kufr", "suitcase"),
        new WordPair("l\u00edstok", "ticket"),
        new WordPair("pas", "passport"),
        new WordPair("banka", "bank"),
        new WordPair("po\u0161ta", "mail"),
        new WordPair("zub\u00e1r", "dentist"),
        new WordPair("sestri\u010dka", "nurse"),
        new WordPair("farm\u00e1r", "farmer"),
        new WordPair("\u017eirafa", "giraffe"),
        new WordPair("tiger", "tiger"),
        new WordPair("korytna\u010dka", "turtle"),
        new WordPair("had", "snake"),
        new WordPair("pav\u00fak", "spider"),
        new WordPair("mot\u00fd\u013e", "butterfly"),
        new WordPair("mravec", "ant"),
        new WordPair("koh\u00fat", "rooster"),
        new WordPair("sliepka", "hen"),
        new WordPair("holub", "pigeon"),
        new WordPair("sova", "owl"),
        new WordPair("jele\u0148", "deer"),
        new WordPair("zajac", "rabbit"),
        new WordPair("potkan", "rat"),
        new WordPair("netopier", "bat"),
        new WordPair("cestoviny", "pasta"),
        new WordPair("jogurt", "yogurt"),
        new WordPair("\u0161unka", "ham"),
        new WordPair("klob\u00e1sa", "sausage"),
        new WordPair("uhorka", "cucumber"),
        new WordPair("\u0161pen\u00e1t", "spinach"),
        new WordPair("hr\u00edb", "mushroom"),
        new WordPair("med", "honey"),
        new WordPair("orech", "nut"),
        new WordPair("olej", "oil"),
        new WordPair("korenie", "spice"),
        new WordPair("m\u00faka", "flour"),
        new WordPair("palacinka", "pancake"),
        new WordPair("su\u0161ienka", "biscuit"),
        new WordPair("suk\u0148a", "skirt"),
        new WordPair("oblek", "suit"),
        new WordPair("py\u017eamo", "pajamas"),
        new WordPair("opasok", "belt"),
        new WordPair("prste\u0148", "ring"),
        new WordPair("pe\u0148a\u017eenka", "wallet"),
        new WordPair("batoh", "backpack"),
        new WordPair("d\u00e1\u017ednik", "umbrella"),
        new WordPair("okuliare", "glasses"),
        new WordPair("sp\u00e1l\u0148a", "bedroom"),
        new WordPair("balk\u00f3n", "balcony"),
        new WordPair("gar\u00e1\u017e", "garage"),
        new WordPair("plot", "fence"),
        new WordPair("br\u00e1na", "gate"),
        new WordPair("schody", "stairs"),
        new WordPair("v\u00fd\u0165ah", "elevator"),
        new WordPair("koberec", "carpet"),
        new WordPair("vank\u00fa\u0161", "pillow"),
        new WordPair("prikr\u00fdvka", "blanket"),
        new WordPair("uter\u00e1k", "towel"),
        new WordPair("mydlo", "soap"),
        new WordPair("kefa", "brush"),
        new WordPair("\u0161amp\u00f3n", "shampoo"),
        new WordPair("hrn\u010dek", "mug"),
        new WordPair("f\u013ea\u0161a", "bottle"),
        new WordPair("spor\u00e1k", "stove"),
        new WordPair("r\u00fara", "oven"),
        new WordPair("chladni\u010dka", "fridge"),
        new WordPair("z\u00e1mok", "lock"),
        new WordPair("n\u00e1mestie", "square"),
        new WordPair("kostol", "church"),
        new WordPair("ve\u017ea", "tower"),
        new WordPair("m\u00fazeum", "museum"),
        new WordPair("kni\u017enica", "library"),
        new WordPair("kaviare\u0148", "cafe"),
        new WordPair("pek\u00e1r\u0148a", "bakery"),
        new WordPair("lek\u00e1re\u0148", "pharmacy"),
        new WordPair("supermarket", "supermarket"),
        new WordPair("parkovisko", "parking"),
        new WordPair("chodn\u00edk", "sidewalk"),
        new WordPair("tunel", "tunnel"),
        new WordPair("lo\u010f", "boat"),
        new WordPair("motorka", "motorcycle"),
        new WordPair("metro", "subway"),
        new WordPair("taxi", "taxi"),
        new WordPair("b\u00farka", "storm"),
        new WordPair("hmla", "fog"),
        new WordPair("mr\u00e1z", "frost"),
        new WordPair("\u013ead", "ice"),
        new WordPair("d\u00faha", "rainbow"),
        new WordPair("jazero", "lake"),
        new WordPair("potok", "stream"),
        new WordPair("ostrov", "island"),
        new WordPair("pl\u00e1\u017e", "beach"),
        new WordPair("p\u00fa\u0161\u0165", "desert"),
        new WordPair("pole", "field"),
        new WordPair("rastlina", "plant"),
        new WordPair("kore\u0148", "root"),
        new WordPair("vetva", "branch"),
        new WordPair("hodina", "hour"),
        new WordPair("min\u00fata", "minute"),
        new WordPair("polnoc", "midnight"),
        new WordPair("poludnie", "noon"),
        new WordPair("Vianoce", "christmas"),
        new WordPair("n\u00e1pad", "idea"),
        new WordPair("probl\u00e9m", "problem"),
        new WordPair("ot\u00e1zka", "question"),
        new WordPair("pr\u00edbeh", "story"),
        new WordPair("spr\u00e1va", "message"),
        new WordPair("noviny", "newspaper"),
        new WordPair("jazyk", "language"),
        new WordPair("hlas", "voice"),
        new WordPair("ticho", "silence"),
        new WordPair("sen", "dream"),
        new WordPair("pl\u00e1n", "plan"),
        new WordPair("adresa", "address"),
        new WordPair("\u010d\u00edslo", "number"),
        new WordPair("priezvisko", "surname"),
        new WordPair("vek", "age"),
        new WordPair("d\u00e1tum", "date"),
        new WordPair("vec", "thing"),
        new WordPair("vesel\u00fd", "cheerful"),
        new WordPair("nahnevan\u00fd", "angry"),
        new WordPair("nerv\u00f3zny", "nervous"),
        new WordPair("mil\u00fd", "kind"),
        new WordPair("pripraven\u00fd", "ready"),
        new WordPair("\u017eenat\u00fd", "married"),
        new WordPair("vtipn\u00fd", "funny"),
        new WordPair("d\u00f4le\u017eit\u00fd", "important"),
        new WordPair("zauj\u00edmav\u00fd", "interesting"),
        new WordPair("nudn\u00fd", "boring"),
        new WordPair("jednoduch\u00fd", "easy"),
        new WordPair("spr\u00e1vny", "correct"),
        new WordPair("nespr\u00e1vny", "wrong"),
        new WordPair("rovnak\u00fd", "same"),
        new WordPair("r\u00f4zny", "different"),
        new WordPair("posledn\u00fd", "last"),
        new WordPair("vo\u013en\u00fd", "free"),
        new WordPair("ospal\u00fd", "sleepy"),
        new WordPair("kysl\u00fd", "sour"),
        new WordPair("chutn\u00fd", "tasty"),
        new WordPair("such\u00fd", "dry"),
        new WordPair("mokr\u00fd", "wet"),
        new WordPair("tmav\u00fd", "dark"),
        new WordPair("modern\u00fd", "modern"),
        new WordPair("bezpe\u010dn\u00fd", "safe"),
        new WordPair("skvel\u00fd", "great"),
        new WordPair("\u00fa\u017easn\u00fd", "amazing"),
        new WordPair("leniv\u00fd", "lazy"),
        new WordPair("firma", "company"),
        new WordPair("kancel\u00e1ria", "office"),
        new WordPair("sk\u00fa\u0161ka", "exam"),
        new WordPair("zn\u00e1mka", "grade"),
        new WordPair("trieda", "class"),
        new WordPair("tabu\u013ea", "board"),
        new WordPair("krieda", "chalk"),
        new WordPair("zo\u0161it", "notebook"),
        new WordPair("slovn\u00edk", "dictionary"),
        new WordPair("u\u010debnica", "textbook"),
        new WordPair("tenis", "tennis"),
        new WordPair("volejbal", "volleyball"),
        new WordPair("basketbal", "basketball"),
        new WordPair("\u0161ach", "chess"),
        new WordPair("karty", "cards"),
        new WordPair("gitara", "guitar"),
        new WordPair("klav\u00edr", "piano"),
        new WordPair("bubon", "drum"),
        new WordPair("telev\u00edzia", "television"),
        new WordPair("\u010dasopis", "magazine"),
        new WordPair("internet", "internet"),
        new WordPair("fotoapar\u00e1t", "camera"),
        new WordPair("fotografia", "photo"),
        new WordPair("pr\u00edroda", "nature"),
    };

    private static readonly WordPair[] WordsB1 =
    {
        new WordPair("sk\u00fasenos\u0165", "experience"),
        new WordPair("vedomos\u0165", "knowledge"),
        new WordPair("pam\u00e4\u0165", "memory"),
        new WordPair("my\u0161lienka", "thought"),
        new WordPair("d\u00f4vod", "reason"),
        new WordPair("v\u00fdsledok", "result"),
        new WordPair("pr\u00edklad", "example"),
        new WordPair("cie\u013e", "goal"),
        new WordPair("smer", "direction"),
        new WordPair("rie\u0161enie", "solution"),
        new WordPair("rozhovor", "conversation"),
        new WordPair("inform\u00e1cia", "information"),
        new WordPair("ozn\u00e1menie", "announcement"),
        new WordPair("rozhodnutie", "decision"),
        new WordPair("vo\u013eba", "choice"),
        new WordPair("zmena", "change"),
        new WordPair("v\u00fdhoda", "advantage"),
        new WordPair("nev\u00fdhoda", "disadvantage"),
        new WordPair("pr\u00edle\u017eitos\u0165", "opportunity"),
        new WordPair("podmienka", "condition"),
        new WordPair("pravidlo", "rule"),
        new WordPair("z\u00e1kon", "law"),
        new WordPair("pr\u00e1vo", "right"),
        new WordPair("sloboda", "freedom"),
        new WordPair("zodpovednos\u0165", "responsibility"),
        new WordPair("povinnos\u0165", "duty"),
        new WordPair("fakt", "fact"),
        new WordPair("nehoda", "accident"),
        new WordPair("nebezpe\u010denstvo", "danger"),
        new WordPair("bezpe\u010dnos\u0165", "safety"),
        new WordPair("prostredie", "environment"),
        new WordPair("semeno", "seed"),
        new WordPair("\u00faroda", "harvest"),
        new WordPair("p\u00f4da", "soil"),
        new WordPair("jasky\u0148a", "cave"),
        new WordPair("\u00fadolie", "valley"),
        new WordPair("l\u00faka", "meadow"),
        new WordPair("vodop\u00e1d", "waterfall"),
        new WordPair("teplota", "temperature"),
        new WordPair("kl\u00edma", "climate"),
        new WordPair("spolo\u010dnos\u0165", "society"),
        new WordPair("vl\u00e1da", "government"),
        new WordPair("prezident", "president"),
        new WordPair("starosta", "mayor"),
        new WordPair("ob\u010dan", "citizen"),
        new WordPair("susedstvo", "neighborhood"),
        new WordPair("komunita", "community"),
        new WordPair("trad\u00edcia", "tradition"),
        new WordPair("kult\u00fara", "culture"),
        new WordPair("hist\u00f3ria", "history"),
        new WordPair("bud\u00facnos\u0165", "future"),
        new WordPair("minulos\u0165", "past"),
        new WordPair("udalos\u0165", "event"),
        new WordPair("oslava", "celebration"),
        new WordPair("svadba", "wedding"),
        new WordPair("narodenie", "birth"),
        new WordPair("smr\u0165", "death"),
        new WordPair("\u00faraz", "injury"),
        new WordPair("oper\u00e1cia", "operation"),
        new WordPair("recept", "recipe"),
        new WordPair("strava", "diet"),
        new WordPair("posil\u0148ov\u0148a", "gym"),
        new WordPair("sch\u00f4dza", "meeting"),
        new WordPair("plat", "salary"),
        new WordPair("pohovor", "interview"),
        new WordPair("povolanie", "profession"),
        new WordPair("kari\u00e9ra", "career"),
        new WordPair("zamestnanec", "employee"),
        new WordPair("riadite\u013e", "director"),
        new WordPair("klient", "client"),
        new WordPair("z\u00e1kazn\u00edk", "customer"),
        new WordPair("zmluva", "contract"),
        new WordPair("projekt", "project"),
        new WordPair("\u00faloha", "task"),
        new WordPair("term\u00edn", "deadline"),
        new WordPair("da\u0148", "tax"),
        new WordPair("\u00fa\u010det", "bill"),
        new WordPair("p\u00f4\u017ei\u010dka", "loan"),
        new WordPair("dlh", "debt"),
        new WordPair("zisk", "profit"),
        new WordPair("strata", "loss"),
        new WordPair("\u00faspech", "success"),
        new WordPair("ne\u00faspech", "failure"),
        new WordPair("s\u00fa\u0165a\u017e", "competition"),
        new WordPair("ocenenie", "award"),
        new WordPair("reklama", "advertisement"),
        new WordPair("ponuka", "offer"),
        new WordPair("predaj", "sale"),
        new WordPair("dod\u00e1vka", "delivery"),
        new WordPair("ubytovanie", "accommodation"),
        new WordPair("rezerv\u00e1cia", "reservation"),
        new WordPair("sprievodca", "guide"),
        new WordPair("pamiatka", "monument"),
        new WordPair("hranica", "border"),
        new WordPair("bato\u017eina", "luggage"),
        new WordPair("let", "flight"),
        new WordPair("me\u0161kanie", "delay"),
        new WordPair("odchod", "departure"),
        new WordPair("pr\u00edchod", "arrival"),
        new WordPair("v\u00fdmena", "exchange"),
        new WordPair("odpove\u010f", "answer"),
        new WordPair("diskusia", "discussion"),
        new WordPair("sp\u00f4sob", "way"),
        new WordPair("typ", "type"),
        new WordPair("tvar", "shape"),
        new WordPair("ve\u013ekos\u0165", "size"),
        new WordPair("kvalita", "quality"),
        new WordPair("hodnota", "value"),
        new WordPair("chu\u0165", "taste"),
        new WordPair("zvuk", "sound"),
        new WordPair("r\u00fdchlos\u0165", "speed"),
        new WordPair("vzdialenos\u0165", "distance"),
        new WordPair("v\u00e1ha", "weight"),
        new WordPair("tma", "darkness"),
        new WordPair("tie\u0148", "shadow"),
        new WordPair("pohyb", "movement"),
        new WordPair("prest\u00e1vka", "break"),
        new WordPair("zvyk", "habit"),
        new WordPair("v\u00fdnimka", "exception"),
        new WordPair("chyba", "mistake"),
        new WordPair("por\u00e1\u017eka", "defeat"),
        new WordPair("v\u00ed\u0165azstvo", "victory"),
        new WordPair("zru\u010dnos\u0165", "skill"),
        new WordPair("vzdelanie", "education"),
        new WordPair("v\u00fdskum", "research"),
        new WordPair("objav", "discovery"),
        new WordPair("vyn\u00e1lez", "invention"),
        new WordPair("technol\u00f3gia", "technology"),
        new WordPair("veda", "science"),
        new WordPair("umenie", "art"),
        new WordPair("literat\u00fara", "literature"),
        new WordPair("b\u00e1se\u0148", "poem"),
        new WordPair("rom\u00e1n", "novel"),
        new WordPair("s\u00fahlas", "agreement"),
        new WordPair("odvaha", "courage"),
        new WordPair("trpezlivos\u0165", "patience"),
        new WordPair("tajomstvo", "secret"),
        new WordPair("prekvapenie", "surprise"),
        new WordPair("dar\u010dek", "gift"),
        new WordPair("osud", "fate"),
        new WordPair("rozhodn\u00fa\u0165", "decide"),
        new WordPair("porovna\u0165", "compare"),
        new WordPair("op\u00edsa\u0165", "describe"),
        new WordPair("navrhn\u00fa\u0165", "suggest"),
        new WordPair("odporu\u010di\u0165", "recommend"),
        new WordPair("dovoli\u0165", "allow"),
        new WordPair("zak\u00e1za\u0165", "forbid"),
        new WordPair("s\u013e\u00fabi\u0165", "promise"),
        new WordPair("presved\u010di\u0165", "convince"),
        new WordPair("dohodn\u00fa\u0165", "agree"),
        new WordPair("h\u00e1da\u0165", "argue"),
        new WordPair("chv\u00e1li\u0165", "praise"),
        new WordPair("kritizova\u0165", "criticize"),
        new WordPair("vyrie\u0161i\u0165", "solve"),
        new WordPair("dokon\u010di\u0165", "complete"),
        new WordPair("pokra\u010dova\u0165", "continue"),
        new WordPair("preru\u0161i\u0165", "interrupt"),
        new WordPair("zlep\u0161i\u0165", "improve"),
        new WordPair("zn\u00ed\u017ei\u0165", "decrease"),
        new WordPair("zv\u00fd\u0161i\u0165", "increase"),
        new WordPair("mera\u0165", "measure"),
        new WordPair("v\u00e1\u017ei\u0165", "weigh"),
        new WordPair("vypo\u010d\u00edta\u0165", "calculate"),
        new WordPair("objavi\u0165", "discover"),
        new WordPair("vyn\u00e1js\u0165", "invent"),
        new WordPair("vytvori\u0165", "create"),
        new WordPair("zni\u010di\u0165", "destroy"),
        new WordPair("zachr\u00e1ni\u0165", "rescue"),
        new WordPair("u\u0161etri\u0165", "save"),
        new WordPair("chr\u00e1ni\u0165", "protect"),
        new WordPair("vlastni\u0165", "own"),
        new WordPair("nen\u00e1vidie\u0165", "hate"),
        new WordPair("dotkn\u00fa\u0165", "touch"),
        new WordPair("kopa\u0165", "kick"),
        new WordPair("zdvihn\u00fa\u0165", "lift"),
        new WordPair("predstavi\u0165", "introduce"),
        new WordPair("z\u00fa\u010dastni\u0165", "participate"),
        new WordPair("pripomen\u00fa\u0165", "remind"),
        new WordPair("spomen\u00fa\u0165", "mention"),
        new WordPair("ozn\u00e1mi\u0165", "announce"),
        new WordPair("odpusti\u0165", "forgive"),
        new WordPair("ospravedlni\u0165", "apologize"),
        new WordPair("s\u0165a\u017eova\u0165", "complain"),
        new WordPair("stara\u0165", "care"),
        new WordPair("d\u00f4verova\u0165", "trust"),
        new WordPair("riskova\u0165", "risk"),
        new WordPair("z\u00e1visie\u0165", "depend"),
        new WordPair("ovplyvni\u0165", "affect"),
        new WordPair("ovl\u00e1da\u0165", "control"),
        new WordPair("riadi\u0165", "manage"),
        new WordPair("organizova\u0165", "organize"),
        new WordPair("nav\u0161t\u00edvi\u0165", "visit"),
        new WordPair("\u0161epka\u0165", "whisper"),
        new WordPair("tlieska\u0165", "clap"),
        new WordPair("m\u00e1va\u0165", "wave"),
        new WordPair("st\u00fapa\u0165", "climb"),
        new WordPair("v\u00e1\u017eny", "serious"),
        new WordPair("pokojn\u00fd", "calm"),
        new WordPair("hrd\u00fd", "proud"),
        new WordPair("osamel\u00fd", "lonely"),
        new WordPair("prekvapen\u00fd", "surprised"),
        new WordPair("zanepr\u00e1zdnen\u00fd", "busy"),
        new WordPair("zdvoril\u00fd", "polite"),
        new WordPair("\u0161tedr\u00fd", "generous"),
        new WordPair("\u010destn\u00fd", "honest"),
        new WordPair("trpezliv\u00fd", "patient"),
        new WordPair("pracovit\u00fd", "hardworking"),
        new WordPair("odv\u00e1\u017eny", "brave"),
        new WordPair("hlu\u010dn\u00fd", "noisy"),
        new WordPair("svetl\u00fd", "bright"),
        new WordPair("ostr\u00fd", "sharp"),
        new WordPair("hladk\u00fd", "smooth"),
        new WordPair("drsn\u00fd", "rough"),
        new WordPair("nebezpe\u010dn\u00fd", "dangerous"),
        new WordPair("hork\u00fd", "bitter"),
        new WordPair("hrozn\u00fd", "terrible"),
        new WordPair("zvl\u00e1\u0161tny", "strange"),
        new WordPair("oby\u010dajn\u00fd", "ordinary"),
        new WordPair("cel\u00fd", "whole"),
        new WordPair("hlavn\u00fd", "main"),
        new WordPair("miestny", "local"),
        new WordPair("zahrani\u010dn\u00fd", "foreign"),
        new WordPair("verejn\u00fd", "public"),
        new WordPair("s\u00fakromn\u00fd", "private"),
        new WordPair("schopn\u00fd", "able"),
        new WordPair("spokojn\u00fd", "satisfied"),
        new WordPair("\u00fanavn\u00fd", "tiring"),
        new WordPair("zlo\u017eit\u00fd", "complicated"),
        new WordPair("jedine\u010dn\u00fd", "unique"),
    };

    private static readonly WordPair[] WordsB2 =
    {
        new WordPair("schopnos\u0165", "ability"),
        new WordPair("vlastnos\u0165", "trait"),
        new WordPair("\u010drta", "feature"),
        new WordPair("v\u00fdvoj", "development"),
        new WordPair("pokrok", "progress"),
        new WordPair("rast", "growth"),
        new WordPair("\u00fapadok", "decline"),
        new WordPair("kr\u00edza", "crisis"),
        new WordPair("vplyv", "influence"),
        new WordPair("pr\u00ed\u010dina", "cause"),
        new WordPair("n\u00e1sledok", "effect"),
        new WordPair("zdroj", "resource"),
        new WordPair("n\u00e1klad", "cost"),
        new WordPair("v\u00fddavok", "expense"),
        new WordPair("pr\u00edjem", "income"),
        new WordPair("majetok", "property"),
        new WordPair("bohatstvo", "wealth"),
        new WordPair("chudoba", "poverty"),
        new WordPair("rovnos\u0165", "equality"),
        new WordPair("spravodlivos\u0165", "justice"),
        new WordPair("nez\u00e1vislos\u0165", "independence"),
        new WordPair("z\u00e1vislos\u0165", "addiction"),
        new WordPair("prek\u00e1\u017eka", "obstacle"),
        new WordPair("v\u00fdzva", "challenge"),
        new WordPair("odborn\u00edk", "expert"),
        new WordPair("za\u010diato\u010dn\u00edk", "beginner"),
        new WordPair("strat\u00e9gia", "strategy"),
        new WordPair("okolnos\u0165", "circumstance"),
        new WordPair("skuto\u010dnos\u0165", "reality"),
        new WordPair("mo\u017enos\u0165", "possibility"),
        new WordPair("priestor", "space"),
        new WordPair("oblas\u0165", "region"),
        new WordPair("\u0161tvr\u0165", "district"),
        new WordPair("budova", "building"),
        new WordPair("dia\u013enica", "highway"),
        new WordPair("kri\u017eovatka", "intersection"),
        new WordPair("doprava", "traffic"),
        new WordPair("vozidlo", "vehicle"),
        new WordPair("cestuj\u00faci", "passenger"),
        new WordPair("jazda", "ride"),
        new WordPair("ochrana", "protection"),
        new WordPair("zne\u010distenie", "pollution"),
        new WordPair("odpad", "waste"),
        new WordPair("recykl\u00e1cia", "recycling"),
        new WordPair("energia", "energy"),
        new WordPair("elektrina", "electricity"),
        new WordPair("uhlie", "coal"),
        new WordPair("plyn", "gas"),
        new WordPair("palivo", "fuel"),
        new WordPair("spotreba", "consumption"),
        new WordPair("druh", "species"),
        new WordPair("ovzdu\u0161ie", "air"),
        new WordPair("zemetrasenie", "earthquake"),
        new WordPair("povode\u0148", "flood"),
        new WordPair("sucho", "drought"),
        new WordPair("hurik\u00e1n", "hurricane"),
        new WordPair("lie\u010dba", "treatment"),
        new WordPair("diagn\u00f3za", "diagnosis"),
        new WordPair("pr\u00edznak", "symptom"),
        new WordPair("infekcia", "infection"),
        new WordPair("v\u00edrus", "virus"),
        new WordPair("bakt\u00e9ria", "bacteria"),
        new WordPair("alergia", "allergy"),
        new WordPair("tabletka", "pill"),
        new WordPair("prevencia", "prevention"),
        new WordPair("du\u0161evn\u00fd", "mental"),
        new WordPair("telesn\u00fd", "physical"),
        new WordPair("rovnov\u00e1ha", "balance"),
        new WordPair("turista", "tourist"),
        new WordPair("turizmus", "tourism"),
        new WordPair("v\u00fdh\u013ead", "view"),
        new WordPair("v\u00edzum", "visa"),
        new WordPair("vedec", "scientist"),
        new WordPair("pokus", "experiment"),
        new WordPair("laborat\u00f3rium", "laboratory"),
        new WordPair("d\u00f4kaz", "evidence"),
        new WordPair("tvrdenie", "claim"),
        new WordPair("\u0161tatistika", "statistics"),
        new WordPair("\u00fadaje", "data"),
        new WordPair("sie\u0165", "network"),
        new WordPair("pripojenie", "connection"),
        new WordPair("aplik\u00e1cia", "application"),
        new WordPair("s\u00fabor", "file"),
        new WordPair("prie\u010dinok", "folder"),
        new WordPair("obrazovka", "screen"),
        new WordPair("tla\u010didlo", "button"),
        new WordPair("heslo", "password"),
        new WordPair("sign\u00e1l", "signal"),
        new WordPair("bat\u00e9ria", "battery"),
        new WordPair("vo\u013eby", "election"),
        new WordPair("kandid\u00e1t", "candidate"),
        new WordPair("politika", "politics"),
        new WordPair("s\u00fad", "court"),
        new WordPair("sudca", "judge"),
        new WordPair("pr\u00e1vnik", "lawyer"),
        new WordPair("trest", "punishment"),
        new WordPair("v\u00e4zenie", "prison"),
        new WordPair("zlo\u010din", "crime"),
        new WordPair("zlo\u010dinec", "criminal"),
        new WordPair("obe\u0165", "victim"),
        new WordPair("svedok", "witness"),
        new WordPair("vy\u0161etrovanie", "investigation"),
        new WordPair("arm\u00e1da", "army"),
        new WordPair("vojak", "soldier"),
        new WordPair("vojna", "war"),
        new WordPair("mier", "peace"),
        new WordPair("bitka", "battle"),
        new WordPair("konflikt", "conflict"),
        new WordPair("demokracia", "democracy"),
        new WordPair("kr\u00e1\u013e", "king"),
        new WordPair("kr\u00e1\u013eovn\u00e1", "queen"),
        new WordPair("rozpo\u010det", "budget"),
        new WordPair("ekon\u00f3mia", "economy"),
        new WordPair("spotrebite\u013e", "consumer"),
        new WordPair("v\u00fdrobok", "product"),
        new WordPair("slu\u017eba", "service"),
        new WordPair("dopyt", "demand"),
        new WordPair("infl\u00e1cia", "inflation"),
        new WordPair("\u00faver", "credit"),
        new WordPair("invest\u00edcia", "investment"),
        new WordPair("investova\u0165", "invest"),
        new WordPair("zar\u00e1ba\u0165", "earn"),
        new WordPair("obchodova\u0165", "trade"),
        new WordPair("pokro\u010dil\u00fd", "advanced"),
        new WordPair("ochotn\u00fd", "willing"),
        new WordPair("zodpovedn\u00fd", "responsible"),
        new WordPair("spo\u013eahliv\u00fd", "reliable"),
        new WordPair("sebavedom\u00fd", "confident"),
        new WordPair("skromn\u00fd", "modest"),
        new WordPair("tolerantn\u00fd", "tolerant"),
        new WordPair("\u00faprimn\u00fd", "sincere"),
        new WordPair("priamy", "direct"),
        new WordPair("jasn\u00fd", "clear"),
        new WordPair("zrejm\u00fd", "obvious"),
        new WordPair("pravdepodobn\u00fd", "likely"),
        new WordPair("mo\u017en\u00fd", "possible"),
        new WordPair("nemo\u017en\u00fd", "impossible"),
        new WordPair("potrebn\u00fd", "necessary"),
        new WordPair("u\u017eito\u010dn\u00fd", "useful"),
        new WordPair("zbyto\u010dn\u00fd", "useless"),
        new WordPair("\u0161kodliv\u00fd", "harmful"),
        new WordPair("prospe\u0161n\u00fd", "beneficial"),
        new WordPair("krehk\u00fd", "fragile"),
        new WordPair("pevn\u00fd", "solid"),
        new WordPair("pru\u017en\u00fd", "flexible"),
        new WordPair("hust\u00fd", "dense"),
        new WordPair("n\u00e1ro\u010dn\u00fd", "demanding"),
        new WordPair("zvy\u010dajn\u00fd", "usual"),
        new WordPair("neobvykl\u00fd", "unusual"),
        new WordPair("n\u00e1dhern\u00fd", "gorgeous"),
        new WordPair("sklaman\u00fd", "disappointed"),
        new WordPair("frustrovan\u00fd", "frustrated"),
        new WordPair("v\u010fa\u010dn\u00fd", "grateful"),
        new WordPair("zvedav\u00fd", "curious"),
        new WordPair("s\u00fastreden\u00fd", "focused"),
        new WordPair("odhodlan\u00fd", "determined"),
        new WordPair("vy\u010derpan\u00fd", "exhausted"),
        new WordPair("z\u00fafal\u00fd", "desperate"),
        new WordPair("zm\u00e4ten\u00fd", "confused"),
        new WordPair("\u0161okovan\u00fd", "shocked"),
        new WordPair("vystresovan\u00fd", "stressed"),
        new WordPair("uvo\u013enen\u00fd", "relaxed"),
        new WordPair("nad\u0161en\u00fd", "excited"),
        new WordPair("dostupn\u00fd", "available"),
        new WordPair("medzin\u00e1rodn\u00fd", "international"),
        new WordPair("tvrdohlav\u00fd", "stubborn"),
        new WordPair("vytrval\u00fd", "persistent"),
        new WordPair("dosiahnu\u0165", "achieve"),
        new WordPair("zvl\u00e1dnu\u0165", "handle"),
        new WordPair("zabezpe\u010di\u0165", "ensure"),
        new WordPair("umo\u017eni\u0165", "enable"),
        new WordPair("zabr\u00e1ni\u0165", "prevent"),
        new WordPair("podpori\u0165", "support"),
        new WordPair("odmietnu\u0165", "refuse"),
        new WordPair("schv\u00e1li\u0165", "approve"),
        new WordPair("podp\u00edsa\u0165", "sign"),
        new WordPair("obmedzi\u0165", "limit"),
        new WordPair("nariadi\u0165", "command"),
        new WordPair("vy\u017eadova\u0165", "require"),
        new WordPair("predpoklada\u0165", "assume"),
        new WordPair("o\u010dak\u00e1va\u0165", "expect"),
        new WordPair("pria\u0165", "wish"),
        new WordPair("z\u00e1vidie\u0165", "envy"),
        new WordPair("obdivova\u0165", "admire"),
        new WordPair("re\u0161pektova\u0165", "respect"),
        new WordPair("podce\u0148ova\u0165", "underestimate"),
        new WordPair("pochybova\u0165", "doubt"),
        new WordPair("zaru\u010di\u0165", "guarantee"),
        new WordPair("varova\u0165", "warn"),
        new WordPair("povzbudi\u0165", "encourage"),
        new WordPair("venova\u0165", "devote"),
        new WordPair("p\u00f4sobi\u0165", "operate"),
        new WordPair("vies\u0165", "lead"),
        new WordPair("predpoveda\u0165", "predict"),
        new WordPair("odhadn\u00fa\u0165", "estimate"),
        new WordPair("zariadi\u0165", "arrange"),
        new WordPair("zv\u00e1\u017ei\u0165", "consider"),
        new WordPair("preferova\u0165", "prefer"),
        new WordPair("v\u00e1ha\u0165", "hesitate"),
        new WordPair("pon\u00e1h\u013ea\u0165", "rush"),
        new WordPair("prekona\u0165", "overcome"),
        new WordPair("s\u00fa\u0165a\u017ei\u0165", "compete"),
        new WordPair("podv\u00e1dza\u0165", "cheat"),
        new WordPair("klama\u0165", "deceive"),
        new WordPair("podozrieva\u0165", "suspect"),
        new WordPair("obvini\u0165", "accuse"),
        new WordPair("prizna\u0165", "admit"),
        new WordPair("poprie\u0165", "deny"),
        new WordPair("hrozi\u0165", "threaten"),
        new WordPair("spolupracova\u0165", "cooperate"),
        new WordPair("spolieha\u0165", "rely"),
        new WordPair("poradi\u0165", "advise"),
        new WordPair("s\u00fahlasi\u0165", "consent"),
        new WordPair("blaho\u017eela\u0165", "congratulate"),
        new WordPair("priv\u00edta\u0165", "welcome"),
        new WordPair("upravi\u0165", "modify"),
        new WordPair("po\u0161kodi\u0165", "damage"),
        new WordPair("zrani\u0165", "hurt"),
        new WordPair("lie\u010di\u0165", "cure"),
        new WordPair("vylie\u010di\u0165", "heal"),
        new WordPair("d\u00fdcha\u0165", "breathe"),
        new WordPair("trpie\u0165", "suffer"),
        new WordPair("pre\u017ei\u0165", "survive"),
        new WordPair("zomrie\u0165", "die"),
        new WordPair("r\u00e1s\u0165", "grow"),
        new WordPair("klesn\u00fa\u0165", "drop"),
        new WordPair("roz\u0161\u00edri\u0165", "expand"),
        new WordPair("vyvin\u00fa\u0165", "develop"),
        new WordPair("stiahnu\u0165", "download"),
        new WordPair("nahra\u0165", "upload"),
        new WordPair("zdie\u013ea\u0165", "share"),
        new WordPair("klikn\u00fa\u0165", "click"),
        new WordPair("vymaza\u0165", "delete"),
        new WordPair("ulo\u017ei\u0165", "store"),
        new WordPair("nastavi\u0165", "adjust"),
        new WordPair("skontrolova\u0165", "check"),
        new WordPair("zru\u0161i\u0165", "cancel"),
        new WordPair("don\u00fati\u0165", "force"),
        new WordPair("zriedka", "rarely"),
        new WordPair("ob\u010das", "occasionally"),
        new WordPair("okam\u017eite", "immediately"),
        new WordPair("pravdepodobne", "probably"),
        new WordPair("ur\u010dite", "certainly"),
        new WordPair("rozhodne", "definitely"),
        new WordPair("postupne", "gradually"),
        new WordPair("n\u00e1hle", "suddenly"),
        new WordPair("medzit\u00fdm", "meanwhile"),
        new WordPair("napriek", "despite"),
        new WordPair("hoci", "although"),
        new WordPair("zatia\u013e\u010do", "whereas"),
        new WordPair("v\u00e4\u010d\u0161inou", "mostly"),
        new WordPair("\u00faplne", "completely"),
        new WordPair("zvy\u010dajne", "usually"),
        new WordPair("nakoniec", "eventually"),
    };

    private static readonly WordPair[] WordsC1 =
    {
        new WordPair("hypot\u00e9za", "hypothesis"),
        new WordPair("predpoklad", "assumption"),
        new WordPair("d\u00f4sledok", "consequence"),
        new WordPair("postoj", "attitude"),
        new WordPair("pr\u00edstup", "approach"),
        new WordPair("met\u00f3da", "method"),
        new WordPair("postup", "procedure"),
        new WordPair("z\u00e1sada", "principle"),
        new WordPair("te\u00f3ria", "theory"),
        new WordPair("pojem", "concept"),
        new WordPair("podstata", "essence"),
        new WordPair("kontext", "context"),
        new WordPair("rozsah", "extent"),
        new WordPair("mierka", "scale"),
        new WordPair("\u0161trukt\u00fara", "structure"),
        new WordPair("funkcia", "function"),
        new WordPair("mechanizmus", "mechanism"),
        new WordPair("syst\u00e9m", "system"),
        new WordPair("proces", "process"),
        new WordPair("cyklus", "cycle"),
        new WordPair("f\u00e1za", "phase"),
        new WordPair("etapa", "stage"),
        new WordPair("krit\u00e9rium", "criterion"),
        new WordPair("\u0161tandard", "standard"),
        new WordPair("obmedzenie", "limitation"),
        new WordPair("bari\u00e9ra", "barrier"),
        new WordPair("iniciat\u00edva", "initiative"),
        new WordPair("reforma", "reform"),
        new WordPair("diplomacia", "diplomacy"),
        new WordPair("rokovanie", "negotiation"),
        new WordPair("kompromis", "compromise"),
        new WordPair("dohoda", "deal"),
        new WordPair("poru\u0161enie", "violation"),
        new WordPair("spor", "dispute"),
        new WordPair("rozsudok", "verdict"),
        new WordPair("svedectvo", "testimony"),
        new WordPair("\u00fastava", "constitution"),
        new WordPair("parlament", "parliament"),
        new WordPair("revol\u00facia", "revolution"),
        new WordPair("ideol\u00f3gia", "ideology"),
        new WordPair("propaganda", "propaganda"),
        new WordPair("cenz\u00fara", "censorship"),
        new WordPair("korupcia", "corruption"),
        new WordPair("byrokracia", "bureaucracy"),
        new WordPair("efekt\u00edvnos\u0165", "efficiency"),
        new WordPair("produktivita", "productivity"),
        new WordPair("monopol", "monopoly"),
        new WordPair("kapit\u00e1l", "capital"),
        new WordPair("\u0161pekul\u00e1cia", "speculation"),
        new WordPair("transparentnos\u0165", "transparency"),
        new WordPair("taktika", "tactics"),
        new WordPair("v\u00edzia", "vision"),
        new WordPair("priorita", "priority"),
        new WordPair("dilema", "dilemma"),
        new WordPair("paradox", "paradox"),
        new WordPair("kontrast", "contrast"),
        new WordPair("metafora", "metaphor"),
        new WordPair("t\u00e9ma", "topic"),
        new WordPair("z\u00e1ver", "conclusion"),
        new WordPair("odkaz", "reference"),
        new WordPair("pozn\u00e1mka", "remark"),
        new WordPair("vzorka", "sample"),
        new WordPair("meranie", "measurement"),
        new WordPair("priemer", "average"),
        new WordPair("pomer", "ratio"),
        new WordPair("pravdepodobnos\u0165", "probability"),
        new WordPair("n\u00e1hoda", "coincidence"),
        new WordPair("jav", "phenomenon"),
        new WordPair("interpret\u00e1cia", "interpretation"),
        new WordPair("hodnotenie", "evaluation"),
        new WordPair("cti\u017eiados\u0165", "ambition"),
        new WordPair("m\u00fadros\u0165", "wisdom"),
        new WordPair("z\u00fafalstvo", "despair"),
        new WordPair("hr\u00f4za", "horror"),
        new WordPair("zvedavos\u0165", "curiosity"),
        new WordPair("svedomie", "conscience"),
        new WordPair("mor\u00e1lka", "morality"),
        new WordPair("blahobyt", "prosperity"),
        new WordPair("argument", "argument"),
        new WordPair("zveli\u010dova\u0165", "exaggerate"),
        new WordPair("klebeti\u0165", "gossip"),
        new WordPair("uctieva\u0165", "worship"),
        new WordPair("zradi\u0165", "betray"),
        new WordPair("obhajova\u0165", "defend"),
        new WordPair("zast\u00e1va\u0165", "advocate"),
        new WordPair("oponova\u0165", "oppose"),
        new WordPair("presadzova\u0165", "promote"),
        new WordPair("zavies\u0165", "implement"),
        new WordPair("uskuto\u010dni\u0165", "execute"),
        new WordPair("koordinova\u0165", "coordinate"),
        new WordPair("dohliada\u0165", "supervise"),
        new WordPair("monitorova\u0165", "monitor"),
        new WordPair("regulova\u0165", "regulate"),
        new WordPair("vyjedn\u00e1va\u0165", "negotiate"),
        new WordPair("prisp\u00f4sobi\u0165", "adapt"),
        new WordPair("transformova\u0165", "transform"),
        new WordPair("presun\u00fa\u0165", "transfer"),
        new WordPair("zachova\u0165", "preserve"),
        new WordPair("obnovi\u0165", "restore"),
        new WordPair("udr\u017ea\u0165", "maintain"),
        new WordPair("zasiahnu\u0165", "intervene"),
        new WordPair("prispie\u0165", "contribute"),
        new WordPair("anga\u017eova\u0165", "engage"),
        new WordPair("obetova\u0165", "sacrifice"),
        new WordPair("vzoprie\u0165", "resist"),
        new WordPair("protestova\u0165", "protest"),
        new WordPair("manipulova\u0165", "manipulate"),
        new WordPair("vyu\u017e\u00edva\u0165", "exploit"),
        new WordPair("zneu\u017ei\u0165", "abuse"),
        new WordPair("fal\u0161ova\u0165", "forge"),
        new WordPair("ukradn\u00fa\u0165", "steal"),
        new WordPair("vra\u017eda", "murder"),
        new WordPair("analyzova\u0165", "analyze"),
        new WordPair("hodnoti\u0165", "evaluate"),
        new WordPair("pos\u00fadi\u0165", "assess"),
        new WordPair("interpretova\u0165", "interpret"),
        new WordPair("formulova\u0165", "formulate"),
        new WordPair("definova\u0165", "define"),
        new WordPair("\u0161pecifikova\u0165", "specify"),
        new WordPair("rozli\u0161ova\u0165", "distinguish"),
        new WordPair("protire\u010di\u0165", "contradict"),
        new WordPair("vyvr\u00e1ti\u0165", "refute"),
        new WordPair("potvrdi\u0165", "confirm"),
        new WordPair("overi\u0165", "verify"),
        new WordPair("dok\u00e1za\u0165", "prove"),
        new WordPair("preuk\u00e1za\u0165", "demonstrate"),
        new WordPair("nazna\u010di\u0165", "imply"),
        new WordPair("zov\u0161eobecni\u0165", "generalize"),
        new WordPair("zhrn\u00fa\u0165", "summarize"),
        new WordPair("na\u010drtn\u00fa\u0165", "outline"),
        new WordPair("objasni\u0165", "clarify"),
        new WordPair("komentova\u0165", "comment"),
        new WordPair("predv\u00edda\u0165", "foresee"),
        new WordPair("\u0161pekulova\u0165", "speculate"),
        new WordPair("vyvodi\u0165", "deduce"),
        new WordPair("domnieva\u0165", "suppose"),
        new WordPair("odvodi\u0165", "derive"),
        new WordPair("prece\u0148ova\u0165", "overestimate"),
        new WordPair("skresli\u0165", "distort"),
        new WordPair("n\u00fati\u0165", "compel"),
        new WordPair("prehovori\u0165", "persuade"),
        new WordPair("z\u00edska\u0165", "acquire"),
        new WordPair("zdedi\u0165", "inherit"),
        new WordPair("darova\u0165", "donate"),
        new WordPair("splati\u0165", "repay"),
        new WordPair("odlo\u017ei\u0165", "postpone"),
        new WordPair("posilni\u0165", "strengthen"),
        new WordPair("oslabi\u0165", "weaken"),
        new WordPair("zvr\u00e1ti\u0165", "reverse"),
        new WordPair("z\u00e1sadn\u00fd", "fundamental"),
        new WordPair("k\u013e\u00fa\u010dov\u00fd", "crucial"),
        new WordPair("podstatn\u00fd", "essential"),
        new WordPair("relevantn\u00fd", "relevant"),
        new WordPair("v\u00fdznamn\u00fd", "significant"),
        new WordPair("nepodstatn\u00fd", "irrelevant"),
        new WordPair("primeran\u00fd", "adequate"),
        new WordPair("nedostato\u010dn\u00fd", "insufficient"),
        new WordPair("dostato\u010dn\u00fd", "sufficient"),
        new WordPair("nadmern\u00fd", "excessive"),
        new WordPair("efekt\u00edvny", "efficient"),
        new WordPair("\u00fa\u010dinn\u00fd", "effective"),
        new WordPair("presved\u010div\u00fd", "persuasive"),
        new WordPair("vierohodn\u00fd", "credible"),
        new WordPair("nejednozna\u010dn\u00fd", "ambiguous"),
        new WordPair("komplexn\u00fd", "comprehensive"),
        new WordPair("d\u00f4sledn\u00fd", "consistent"),
        new WordPair("o\u010dividn\u00fd", "apparent"),
        new WordPair("z\u00e1mern\u00fd", "deliberate"),
        new WordPair("nevyhnutn\u00fd", "inevitable"),
        new WordPair("dom\u00e1ci", "domestic"),
        new WordPair("hospod\u00e1rsky", "economic"),
        new WordPair("politick\u00fd", "political"),
        new WordPair("kult\u00farny", "cultural"),
        new WordPair("soci\u00e1lny", "social"),
        new WordPair("mor\u00e1lny", "moral"),
        new WordPair("pr\u00e1vny", "legal"),
        new WordPair("nez\u00e1konn\u00fd", "illegal"),
        new WordPair("platn\u00fd", "valid"),
        new WordPair("ofici\u00e1lny", "official"),
        new WordPair("form\u00e1lny", "formal"),
        new WordPair("dobrovo\u013en\u00fd", "voluntary"),
        new WordPair("vhodn\u00fd", "suitable"),
        new WordPair("nevhodn\u00fd", "inappropriate"),
        new WordPair("kompetentn\u00fd", "competent"),
        new WordPair("zanieten\u00fd", "passionate"),
        new WordPair("oddan\u00fd", "dedicated"),
        new WordPair("loj\u00e1lny", "loyal"),
        new WordPair("arogantn\u00fd", "arrogant"),
        new WordPair("nepriate\u013esk\u00fd", "hostile"),
        new WordPair("\u013eahostajn\u00fd", "indifferent"),
        new WordPair("povrchn\u00fd", "superficial"),
        new WordPair("d\u00f4kladn\u00fd", "thorough"),
        new WordPair("krut\u00fd", "cruel"),
        new WordPair("udr\u017eate\u013en\u00fd", "sustainable"),
        new WordPair("av\u0161ak", "however"),
        new WordPair("teda", "therefore"),
        new WordPair("n\u00e1sledne", "subsequently"),
        new WordPair("podobne", "similarly"),
        new WordPair("naopak", "conversely"),
        new WordPair("o\u010dividne", "obviously"),
        new WordPair("\u00famyselne", "deliberately"),
        new WordPair("n\u00e1hodou", "accidentally"),
        new WordPair("\u010diasto\u010dne", "partially"),
    };

    private static readonly WordPair[] WordsC2 =
    {
        new WordPair("ambivalencia", "ambivalence"),
        new WordPair("ap\u00e1tia", "apathy"),
        new WordPair("arogancia", "arrogance"),
        new WordPair("poh\u0155danie", "contempt"),
        new WordPair("pokrytectvo", "hypocrisy"),
        new WordPair("prezieravos\u0165", "foresight"),
        new WordPair("v\u00fdre\u010dnos\u0165", "eloquence"),
        new WordPair("d\u00f4vtip", "wit"),
        new WordPair("pokora", "humility"),
        new WordPair("ctnos\u0165", "virtue"),
        new WordPair("m\u00e1rnivos\u0165", "vanity"),
        new WordPair("neochota", "reluctance"),
        new WordPair("\u00fa\u017eas", "awe"),
        new WordPair("zdesenie", "dismay"),
        new WordPair("z\u00farivos\u0165", "fury"),
        new WordPair("rozhor\u010denie", "indignation"),
        new WordPair("zatrpknutos\u0165", "resentment"),
        new WordPair("nevra\u017eivos\u0165", "animosity"),
        new WordPair("zhovievavos\u0165", "leniency"),
        new WordPair("bezoh\u013eadnos\u0165", "recklessness"),
        new WordPair("tvrdohlavos\u0165", "stubbornness"),
        new WordPair("\u013eahkomyse\u013enos\u0165", "frivolity"),
        new WordPair("zlo\u017eitos\u0165", "complexity"),
        new WordPair("nejednozna\u010dnos\u0165", "ambiguity"),
        new WordPair("premenlivos\u0165", "volatility"),
        new WordPair("krehkos\u0165", "fragility"),
        new WordPair("trvalos\u0165", "durability"),
        new WordPair("pominute\u013enos\u0165", "transience"),
        new WordPair("rozmach", "boom"),
        new WordPair("\u00fastupok", "concession"),
        new WordPair("n\u00e1tlak", "coercion"),
        new WordPair("zastra\u0161ovanie", "intimidation"),
        new WordPair("vydieranie", "extortion"),
        new WordPair("\u00faplatok", "bribe"),
        new WordPair("intrika", "intrigue"),
        new WordPair("podtext", "subtext"),
        new WordPair("konot\u00e1cia", "connotation"),
        new WordPair("odtie\u0148", "nuance"),
        new WordPair("ir\u00f3nia", "irony"),
        new WordPair("sarkazmus", "sarcasm"),
        new WordPair("karikat\u00fara", "caricature"),
        new WordPair("protire\u010denie", "contradiction"),
        new WordPair("predsudok", "prejudice"),
        new WordPair("stereotyp", "stereotype"),
        new WordPair("tabu", "taboo"),
        new WordPair("doktr\u00edna", "doctrine"),
        new WordPair("hegem\u00f3nia", "hegemony"),
        new WordPair("oligarchia", "oligarchy"),
        new WordPair("anarchia", "anarchy"),
        new WordPair("tyrania", "tyranny"),
        new WordPair("suverenita", "sovereignty"),
        new WordPair("jurisdikcia", "jurisdiction"),
        new WordPair("\u017ealoba", "lawsuit"),
        new WordPair("odvolanie", "appeal"),
        new WordPair("\u0161tat\u00fat", "statute"),
        new WordPair("nariadenie", "decree"),
        new WordPair("sankcia", "sanction"),
        new WordPair("clo", "tariff"),
        new WordPair("kv\u00f3ta", "quota"),
        new WordPair("dot\u00e1cia", "subsidy"),
        new WordPair("hypot\u00e9ka", "mortgage"),
        new WordPair("konkurz", "bankruptcy"),
        new WordPair("akviz\u00edcia", "acquisition"),
        new WordPair("f\u00fazia", "merger"),
        new WordPair("kartel", "cartel"),
        new WordPair("oligopol", "oligopoly"),
        new WordPair("mar\u017ea", "margin"),
        new WordPair("akt\u00edva", "assets"),
        new WordPair("pas\u00edva", "liabilities"),
        new WordPair("z\u00e1v\u00e4zok", "obligation"),
        new WordPair("z\u00e1ruka", "warranty"),
        new WordPair("paradigma", "paradigm"),
        new WordPair("empirick\u00fd", "empirical"),
        new WordPair("dedukcia", "deduction"),
        new WordPair("indukcia", "induction"),
        new WordPair("anal\u00f3gia", "analogy"),
        new WordPair("antit\u00e9za", "antithesis"),
        new WordPair("synt\u00e9za", "synthesis"),
        new WordPair("korel\u00e1cia", "correlation"),
        new WordPair("kauzalita", "causality"),
        new WordPair("entropia", "entropy"),
        new WordPair("stimul", "stimulus"),
        new WordPair("rezistencia", "resistance"),
        new WordPair("imunita", "immunity"),
        new WordPair("patog\u00e9n", "pathogen"),
        new WordPair("progn\u00f3za", "prognosis"),
        new WordPair("syndr\u00f3m", "syndrome"),
        new WordPair("deficit", "deficit"),
        new WordPair("terapia", "therapy"),
        new WordPair("genetika", "genetics"),
        new WordPair("mut\u00e1cia", "mutation"),
        new WordPair("organizmus", "organism"),
        new WordPair("metabolizmus", "metabolism"),
        new WordPair("horm\u00f3n", "hormone"),
        new WordPair("enz\u00fdm", "enzyme"),
        new WordPair("kognit\u00edvny", "cognitive"),
        new WordPair("empatia", "empathy"),
        new WordPair("altruizmus", "altruism"),
        new WordPair("egoizmus", "egoism"),
        new WordPair("narcizmus", "narcissism"),
        new WordPair("psychika", "psyche"),
        new WordPair("trauma", "trauma"),
        new WordPair("f\u00f3bia", "phobia"),
        new WordPair("depresia", "depression"),
        new WordPair("\u00fazkos\u0165", "anxiety"),
        new WordPair("panika", "panic"),
        new WordPair("obsesia", "obsession"),
        new WordPair("il\u00fazia", "illusion"),
        new WordPair("halucin\u00e1cia", "hallucination"),
        new WordPair("zmierni\u0165", "mitigate"),
        new WordPair("podkopa\u0165", "undermine"),
        new WordPair("odvr\u00e1ti\u0165", "avert"),
        new WordPair("upevni\u0165", "consolidate"),
        new WordPair("z\u013eah\u010dova\u0165", "downplay"),
        new WordPair("zotrva\u0165", "persist"),
        new WordPair("vydr\u017ea\u0165", "endure"),
        new WordPair("zn\u00e1\u0161a\u0165", "tolerate"),
        new WordPair("ust\u00fapi\u0165", "yield"),
        new WordPair("vzb\u00fari\u0165", "rebel"),
        new WordPair("zrieknu\u0165", "renounce"),
        new WordPair("vzda\u0165", "surrender"),
        new WordPair("odhovori\u0165", "dissuade"),
        new WordPair("podnieti\u0165", "stimulate"),
        new WordPair("odradi\u0165", "deter"),
        new WordPair("usudzova\u0165", "infer"),
        new WordPair("zdiskreditova\u0165", "discredit"),
        new WordPair("o\u010dierni\u0165", "slander"),
        new WordPair("opovrhova\u0165", "scorn"),
        new WordPair("poh\u0155da\u0165", "despise"),
        new WordPair("t\u00fa\u017ei\u0165", "yearn"),
        new WordPair("dychti\u0165", "crave"),
        new WordPair("zbo\u017e\u0148ova\u0165", "adore"),
        new WordPair("zatracova\u0165", "condemn"),
        new WordPair("obh\u00e1ji\u0165", "justify"),
        new WordPair("vyt\u00fdka\u0165", "reproach"),
        new WordPair("karha\u0165", "rebuke"),
        new WordPair("zhaba\u0165", "seize"),
        new WordPair("ovl\u00e1dnu\u0165", "dominate"),
        new WordPair("zanedba\u0165", "neglect"),
        new WordPair("prehliada\u0165", "overlook"),
        new WordPair("zjednodu\u0161i\u0165", "simplify"),
        new WordPair("skomplikova\u0165", "complicate"),
        new WordPair("citova\u0165", "quote"),
        new WordPair("poznamena\u0165", "note"),
        new WordPair("namieta\u0165", "object"),
        new WordPair("pripusti\u0165", "concede"),
        new WordPair("vyhovie\u0165", "comply"),
        new WordPair("poru\u0161i\u0165", "violate"),
        new WordPair("dodr\u017ea\u0165", "abide"),
        new WordPair("zavrhn\u00fa\u0165", "reject"),
        new WordPair("zamietnu\u0165", "dismiss"),
        new WordPair("vymenova\u0165", "appoint"),
        new WordPair("odvola\u0165", "recall"),
        new WordPair("rezignova\u0165", "resign"),
        new WordPair("predstihn\u00fa\u0165", "surpass"),
        new WordPair("ohromi\u0165", "astound"),
        new WordPair("pote\u0161i\u0165", "delight"),
        new WordPair("oslobodi\u0165", "liberate"),
        new WordPair("uv\u00e4zni\u0165", "imprison"),
        new WordPair("usved\u010di\u0165", "convict"),
        new WordPair("vypoveda\u0165", "testify"),
        new WordPair("ambivalentn\u00fd", "ambivalent"),
        new WordPair("poh\u0155dav\u00fd", "contemptuous"),
        new WordPair("pokryteck\u00fd", "hypocritical"),
        new WordPair("v\u00fdre\u010dn\u00fd", "eloquent"),
        new WordPair("d\u00f4vtipn\u00fd", "witty"),
        new WordPair("m\u00e1rniv\u00fd", "vain"),
        new WordPair("neochotn\u00fd", "reluctant"),
        new WordPair("z\u00fariv\u00fd", "furious"),
        new WordPair("rozhor\u010den\u00fd", "indignant"),
        new WordPair("zatrpknut\u00fd", "resentful"),
        new WordPair("zhovievav\u00fd", "lenient"),
        new WordPair("bezoh\u013eadn\u00fd", "reckless"),
        new WordPair("nepostr\u00e1date\u013en\u00fd", "indispensable"),
        new WordPair("nepochopite\u013en\u00fd", "incomprehensible"),
        new WordPair("nepopierate\u013en\u00fd", "undeniable"),
        new WordPair("zjavn\u00fd", "manifest"),
        new WordPair("z\u00e1va\u017en\u00fd", "grave"),
        new WordPair("n\u00e1padn\u00fd", "striking"),
        new WordPair("podmaniv\u00fd", "captivating"),
        new WordPair("ohromuj\u00faci", "overwhelming"),
        new WordPair("zdrvuj\u00faci", "devastating"),
        new WordPair("ni\u010div\u00fd", "destructive"),
        new WordPair("priazniv\u00fd", "favorable"),
        new WordPair("nepriazniv\u00fd", "adverse"),
        new WordPair("zanedbate\u013en\u00fd", "negligible"),
        new WordPair("vzne\u0161en\u00fd", "sublime"),
        new WordPair("svrchovan\u00fd", "sovereign"),
        new WordPair("bezpodmiene\u010dn\u00fd", "unconditional"),
        new WordPair("jednozna\u010dn\u00fd", "unequivocal"),
        new WordPair("doslovn\u00fd", "literal"),
        new WordPair("obrazn\u00fd", "figurative"),
        new WordPair("v\u00fdsti\u017en\u00fd", "concise"),
        new WordPair("zd\u013ahav\u00fd", "tedious"),
        new WordPair("stru\u010dn\u00fd", "brief"),
        new WordPair("bezv\u00fdznamn\u00fd", "trivial"),
        new WordPair("malichern\u00fd", "petty"),
        new WordPair("sk\u00fapy", "stingy"),
        new WordPair("chamtiv\u00fd", "greedy"),
        new WordPair("sebeck\u00fd", "selfish"),
        new WordPair("navy\u0161e", "moreover"),
        new WordPair("doposia\u013e", "hitherto"),
        new WordPair("s\u00fa\u010dasne", "simultaneously"),
        new WordPair("predt\u00fdm", "previously"),
        new WordPair("napokon", "ultimately"),
        new WordPair("v\u0161eobecne", "generally"),
        new WordPair("\u00fadajne", "allegedly"),
        new WordPair("zjavne", "evidently"),
        new WordPair("naoko", "ostensibly"),
        new WordPair("vraj", "reportedly"),
    };

    private static readonly string[] LevelNames = { "A1", "A2", "B1", "B2", "C1", "C2" };


    private enum Direction
    {
        SkToEn = 0,
        EnToSk = 1,
    }

    [SerializeField] private int wordsPerLevel = 10;
    [SerializeField] private int startLevelIndex = 0;
    [SerializeField] private bool singleLevelOnly = false;
    [SerializeField] private bool soundsEnabled = true;
    [SerializeField] private GameObject platformsRoot;
    [SerializeField] private GameObject cameraObject;
    [SerializeField] private float cameraRiseSpeed = 0.4f;
    [SerializeField] private float cameraFollowOffset = 2.5f;
    [SerializeField] private float cameraFollowSpeed = 8f;
    [SerializeField] private float jumpDuration = 0.55f;
    [SerializeField] private float jumpArcHeight = 1.95f;
    [SerializeField] private bool hintsEnabled = true;

    private readonly StringBuilder typed = new StringBuilder();
    private readonly HashSet<int> usedWordIndices = new HashSet<int>();
    private WordPair currentWord;
    private int currentLevelIndex = -1;
    private Direction direction;
    private bool choosingDirection;
    private int score;
    private int bestScore;
    private int stepIndex;
    private bool alive = true;
    private bool jumping;
    private bool paused;
    private int hintIndex;
    private float hintRevealTime;
    private float cameraHalfHeight;
    private float shakeTime;
    private Quaternion baseCameraRotation;
    private AudioSource audioSource;
    private AudioClip sfxCorrect;
    private AudioClip sfxWrong;
    private AudioClip sfxLevelUp;
    private AudioClip sfxGameOver;
    private AudioClip sfxWarning;
    private float warningTimer;

    private TextMeshProUGUI wordLabel;
    private TextMeshProUGUI typedLabel;
    private TextMeshProUGUI scoreLabel;
    private TextMeshProUGUI levelLabel;
    private TextMeshProUGUI bestLabel;
    private TextMeshProUGUI directionLabel;
    private TextMeshProUGUI infoLabel;
    private Image gameOverOverlay;

    private string Answer => direction == Direction.SkToEn ? currentWord.en : currentWord.sk;
    private string Prompt => direction == Direction.SkToEn ? currentWord.sk : currentWord.en;

    private void Start()
    {
        Time.timeScale = 1f;

        if (platformsRoot == null)
        {
            platformsRoot = GameObject.Find("Platforms");
        }


        bestScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        direction = (Direction)PlayerPrefs.GetInt(DirectionKey, (int)Direction.SkToEn);

        if (cameraObject == null && Camera.main != null)
        {
            cameraObject = Camera.main.gameObject;
        }

        baseCameraRotation = cameraObject.transform.rotation;

        var camera = cameraObject.GetComponent<Camera>();
        float cameraDistance = Mathf.Abs(cameraObject.transform.position.z - transform.position.z);
        cameraHalfHeight = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad) * cameraDistance
            + Mathf.Tan(Mathf.Abs(cameraObject.transform.eulerAngles.x) * Mathf.Deg2Rad) * cameraDistance;

        EnsureAudio();
        BuildUi();
        startLevelIndex = Mathf.Clamp(startLevelIndex, 0, LevelNames.Length - 1);
        wordsPerLevel = Mathf.Max(1, wordsPerLevel);
        SelectWord(0);
        RefreshLabels();

        choosingDirection = true;
        ShowDirectionChoice();

        if (Keyboard.current != null)
        {
            Keyboard.current.onTextInput += OnTextInput;
        }
        else
        {
            Debug.LogError("TypingGameController: no keyboard detected (new Input System).");
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;

        if (Keyboard.current != null)
        {
            Keyboard.current.onTextInput -= OnTextInput;
        }
    }

    private void Update()
    {
        if (choosingDirection)
        {
            HandleDirectionChoice();
            return;
        }

        if (alive && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetPaused(!paused);
        }

        if (paused || !alive)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                Restart();
            }

            return;
        }

        if (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame && typed.Length > 0)
        {
            typed.Length--;
            RefreshLabels();
        }

        if (!jumping && hintRevealTime > 0f)
        {
            hintRevealTime -= Time.deltaTime;
            if (hintRevealTime <= 0f)
            {
                RefreshLabels();
            }
        }

        cameraObject.transform.position += Vector3.up * cameraRiseSpeed * Time.deltaTime;

        float followTarget = transform.position.y - cameraFollowOffset;
        if (cameraObject.transform.position.y < followTarget)
        {
            Vector3 cameraPosition = cameraObject.transform.position;
            cameraPosition.y = Mathf.Min(cameraPosition.y + cameraFollowSpeed * Time.deltaTime, followTarget);
            cameraObject.transform.position = cameraPosition;
        }

        UpdateDangerWarning();

        if (transform.position.y < cameraObject.transform.position.y - cameraHalfHeight)
        {
            Die("Player fell below the camera.");
        }
    }

    private void LateUpdate()
    {
        if (cameraObject == null)
        {
            return;
        }

        if (shakeTime > 0f)
        {
            shakeTime -= Time.deltaTime;
            float falloff = Mathf.Clamp01(shakeTime / ShakeDuration);
            float angle = Mathf.Sin(Time.time * 70f) * ShakeAngle * falloff;
            cameraObject.transform.rotation = baseCameraRotation * Quaternion.Euler(0f, 0f, angle);
        }
        else if (cameraObject.transform.rotation != baseCameraRotation)
        {
            cameraObject.transform.rotation = baseCameraRotation;
        }
    }

    private void SetPaused(bool value)
    {
        paused = value;
        Time.timeScale = paused ? 0f : 1f;
        infoLabel.text = paused ? "PAUZA\nESC pokra\u010dova\u0165\nR restart" : string.Empty;
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void HandleDirectionChoice()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SetDirection(Direction.SkToEn);
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SetDirection(Direction.EnToSk);
        }
    }

    private void SetDirection(Direction value)
    {
        direction = value;
        PlayerPrefs.SetInt(DirectionKey, (int)direction);
        PlayerPrefs.Save();

        typed.Clear();
        choosingDirection = false;
        if (gameOverOverlay != null)
        {
            gameOverOverlay.color = new Color(0f, 0f, 0f, 0f);
        }
        infoLabel.fontSize = 72f;
        infoLabel.text = string.Empty;
        ResetHint();
        RefreshLabels();
    }

    private void ResetHint()
    {
        hintRevealTime = 0f;

        if (!hintsEnabled || currentLevelIndex < 3 || Answer.Length == 0)
        {
            return;
        }

        hintIndex = Random.Range(0, Answer.Length);
        hintRevealTime = HintRevealDuration;
    }

    private void OnTextInput(char c)
    {
        if (!alive || paused || choosingDirection || jumping || !char.IsLetter(c))
        {
            return;
        }

        typed.Append(char.ToLowerInvariant(c));
        string target = Normalize(Answer);

        if (typed.Length >= Answer.Length)
        {
            if (Normalize(typed.ToString()) == target)
            {
                CorrectWord();
            }
            else
            {
                typed.Clear();
                RefreshLabels();
                StartCoroutine(FlashWrong());
                ShowWrongFace();
                PlaySfx(sfxWrong);
                shakeTime = ShakeDuration;
            }
        }
        else
        {
            RefreshLabels();
        }
    }

    private IEnumerator FlashWrong()
    {
        typedLabel.color = new Color(1f, 0.35f, 0.35f);
        yield return new WaitForSeconds(0.15f);
        typedLabel.color = Color.white;
    }

    private void ShowWrongFace()
    {
        string[] faces = { ":(", "X(", ":O", ">_<", "x_x" };
        infoLabel.color = new Color(1f, 0.55f, 0.55f);
        infoLabel.fontSize = 84f;
        infoLabel.text = faces[Random.Range(0, faces.Length)];
        CancelInvoke(nameof(ClearInfoLabel));
        Invoke(nameof(ClearInfoLabel), 0.6f);
    }

    private void ClearInfoLabel()
    {
        if (!alive || paused || choosingDirection) return;
        infoLabel.text = string.Empty;
        infoLabel.fontSize = 72f;
        infoLabel.color = Color.white;
    }

    private IEnumerator FlashCorrect()
    {
        typedLabel.color = new Color(0.4f, 1f, 0.4f);
        scoreLabel.transform.localScale = Vector3.one * 1.15f;
        yield return new WaitForSeconds(0.15f);
        typedLabel.color = Color.white;
        scoreLabel.transform.localScale = Vector3.one;
    }

    private void CorrectWord()
    {
        typed.Clear();
        score++;
        SelectWord(stepIndex + 1);
        RefreshLabels();
        PlaySfx(sfxCorrect);
        StartCoroutine(FlashCorrect());
        StartCoroutine(JumpRoutine());
    }

    private IEnumerator JumpRoutine()
    {
        int next = stepIndex + 1;
        Transform steps = platformsRoot.transform;
        Transform target = steps.GetChild(next % steps.childCount);

        if (next >= steps.childCount)
        {
            float topY = float.MinValue;
            for (int i = 0; i < steps.childCount; i++)
            {
                topY = Mathf.Max(topY, steps.GetChild(i).position.y);
            }

            Vector3 targetPosition = target.position;
            target.position = new Vector3(targetPosition.x, topY + PlatformSpacing, targetPosition.z);
        }

        jumping = true;

        Vector3 start = transform.position;
        Vector3 end = target.position;
        end.y = target.position.y + target.lossyScale.y * 0.5f + 1f;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / jumpDuration;
            float clamped = Mathf.Clamp01(t);
            Vector3 pos = Vector3.Lerp(start, end, clamped);
            pos.y += Mathf.Sin(clamped * Mathf.PI) * jumpArcHeight;
            transform.position = pos;
            yield return null;
        }

        transform.position = end;
        stepIndex = next;
        jumping = false;
    }

    private WordPair[] GetLevelWords(int levelIndex)
    {
        switch (levelIndex)
        {
            case 0: return WordsA1;
            case 1: return WordsA2;
            case 2: return WordsB1;
            case 3: return WordsB2;
            case 4: return WordsC1;
            default: return WordsC2;
        }
    }

    private void SelectWord(int step)
    {
        int baseLevel = Mathf.Clamp(startLevelIndex, 0, LevelNames.Length - 1);
        int targetLevel = singleLevelOnly
            ? baseLevel
            : Mathf.Clamp(baseLevel + (score / Mathf.Max(1, wordsPerLevel)), 0, LevelNames.Length - 1);
        WordPair[] levelWords = GetLevelWords(targetLevel);
        bool levelChanged = currentLevelIndex >= 0 && targetLevel != currentLevelIndex;

        if (targetLevel != currentLevelIndex)
        {
            currentLevelIndex = targetLevel;
            usedWordIndices.Clear();
        }

        if (usedWordIndices.Count >= levelWords.Length)
        {
            usedWordIndices.Clear();
        }

        int index;
        int guard = 0;
        do
        {
            index = Random.Range(0, levelWords.Length);
            guard++;
        } while (usedWordIndices.Contains(index) && guard < 200);

        usedWordIndices.Add(index);
        currentWord = levelWords[index];
        ResetHint();

        if (levelChanged)
        {
            PlaySfx(sfxLevelUp);
            StartCoroutine(PulseLevelLabel());
        }
    }

    private IEnumerator PulseLevelLabel()
    {
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.unscaledDeltaTime;
            float pulse = Mathf.Sin(Mathf.Clamp01(t / 0.3f) * Mathf.PI);
            levelLabel.transform.localScale = Vector3.one * (1f + 0.25f * pulse);
            levelLabel.color = Color.Lerp(LevelColor, Color.white, pulse);
            yield return null;
        }

        levelLabel.transform.localScale = Vector3.one;
        levelLabel.color = LevelColor;
    }

    private void RefreshLabels()
    {
        string answer = Answer;
        wordLabel.text = "Prelo\u017e: " + Prompt;

        var sb = new StringBuilder();
        for (int i = 0; i < answer.Length; i++)
        {
            char letter = i < typed.Length
                ? typed[i]
                : (i == hintIndex && hintRevealTime > 0f ? answer[i] : '_');
            sb.Append(letter);
            if (i < answer.Length - 1)
            {
                sb.Append(' ');
            }
        }

        typedLabel.text = sb.ToString();
        scoreLabel.text = "SK\u00d3RE: <b><color=#FFFFFF>" + score + "</color></b>";
        levelLabel.text = "LEVEL: <b><color=#80CCFF>" + LevelNames[Mathf.Clamp(currentLevelIndex, 0, LevelNames.Length - 1)] + "</color></b>";
        bestLabel.text = "NAJLEP\u0160IE: <b><color=#73FF8C>" + bestScore + "</color></b>";
        directionLabel.text = direction == Direction.SkToEn ? "SK \u2192 EN" : "EN \u2192 SK";
    }

    private static string Normalize(string value)
    {
        string decomposed = value.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);

        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }

    private bool SaveScore()
    {
        if (score <= bestScore)
        {
            return false;
        }

        bestScore = score;
        PlayerPrefs.SetInt(HighScoreKey, bestScore);
        PlayerPrefs.Save();
        bestLabel.text = "NAJLEP\u0160IE: " + bestScore;
        return true;
    }

    private void Die(string reason)
    {
        alive = false;
        bool newBest = SaveScore();
        if (wordLabel != null) wordLabel.color = Color.white;

        shakeTime = ShakeDuration;
        PlaySfx(sfxGameOver);
        StartCoroutine(DeathRoutine());

        if (gameOverOverlay != null)
        {
            gameOverOverlay.color = new Color(0.05f, 0.05f, 0.05f, 0.90f);
        }

        infoLabel.text =
            "<size=120%><b><color=#FF6666>GAME OVER</color></b></size>\n\n" +
            "Sk\u00f3re: <b><color=#73FF8C>" + score + "</color></b>\n" +
            "Spr\u00e1vna odpove\u010f: <color=#FF6666>" + Prompt + " = " + Answer + "</color>" +
            (newBest ? "\n<b><color=#FFD966>NEW BEST!</color></b>" : string.Empty) +
            "\n\n<size=70%><color=#FFFFFF>Stla\u010d R pre re\u0161tart</color></size>";
        infoLabel.color = Color.white;
        infoLabel.fontSize = 72f;
        Debug.Log("Death: " + reason);
    }

    private IEnumerator DeathRoutine()
    {
        var playerRenderer = GetComponentInChildren<Renderer>();
        Vector3 start = transform.position;
        Quaternion startRotation = transform.rotation;

        float t = 0f;
        while (t < 0.7f)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / 0.7f);
            transform.position = start + Vector3.down * (p * p * 3f);
            transform.rotation = startRotation * Quaternion.Euler(0f, 0f, p * 180f);
            yield return null;
        }

        if (playerRenderer != null)
        {
            playerRenderer.enabled = false;
        }
    }


    private void EnsureAudio()
    {
        if (audioSource != null) return;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        sfxCorrect = MakeToneClip("sfx_correct", 880f, 0.08f, 0.18f);
        sfxWrong = MakeToneClip("sfx_wrong", 180f, 0.12f, 0.22f, true);
        sfxLevelUp = MakeSweepClip("sfx_levelup", 440f, 990f, 0.22f, 0.20f);
        sfxGameOver = MakeGameOverClip();
        sfxWarning = MakeToneClip("sfx_warning", 520f, 0.07f, 0.16f, true);
    }

    private static AudioClip MakeGameOverClip()
    {
        int sampleRate = 44100;
        float duration = 0.9f;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        var clip = AudioClip.Create("sfx_gameover", samples, 1, sampleRate, false);
        var data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float p = (float)i / samples;
            float t = (float)i / sampleRate;
            float freq = Mathf.Lerp(420f, 55f, p * p);
            float env = Mathf.Clamp01(1f - p);
            float tone = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.55f;
            float rumble = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.35f * (1f - Mathf.Clamp01((p - 0.2f) / 0.8f));
            float crack = (Mathf.Sin(2f * Mathf.PI * 90f * t) >= 0f ? 1f : -1f) * 0.15f * Mathf.Clamp01(1f - p * 1.5f);
            data[i] = (tone + rumble + crack) * env * 0.35f;
        }
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip MakeToneClip(string name, float freq, float duration, float volume, bool square = false)
    {
        int sampleRate = 44100;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        var clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        var data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float wave = square ? (Mathf.Sin(2f * Mathf.PI * freq * t) >= 0f ? 1f : -1f) : Mathf.Sin(2f * Mathf.PI * freq * t);
            float env = 1f - ((float)i / samples);
            data[i] = wave * env * volume;
        }
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip MakeSweepClip(string name, float fromFreq, float toFreq, float duration, float volume)
    {
        int sampleRate = 44100;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        var clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        var data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float p = (float)i / samples;
            float freq = Mathf.Lerp(fromFreq, toFreq, p);
            float t = (float)i / sampleRate;
            float env = 1f - p;
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * volume;
        }
        clip.SetData(data, 0);
        return clip;
    }

    private void PlaySfx(AudioClip clip)
    {
        if (!soundsEnabled || audioSource == null || clip == null) return;
        audioSource.PlayOneShot(clip);
    }

    private void UpdateDangerWarning()
    {
        if (!alive || jumping) return;
        float dangerLine = cameraObject.transform.position.y - cameraHalfHeight;
        float distance = transform.position.y - dangerLine;
        float warningDistance = 3.5f;

        if (distance < warningDistance)
        {
            float t = Mathf.Clamp01(1f - (distance / warningDistance));
            // visual pulse on word only
            Color danger = Color.Lerp(Color.white, new Color(1f, 0.25f, 0.25f), t);
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * (6f + t * 10f));
            wordLabel.color = Color.Lerp(Color.white, danger, pulse);

            warningTimer -= Time.deltaTime;
            float interval = Mathf.Lerp(0.7f, 0.18f, t);
            if (warningTimer <= 0f)
            {
                PlaySfx(sfxWarning);
                warningTimer = interval;
            }
        }
        else
        {
            warningTimer = 0f;
            if (wordLabel != null) wordLabel.color = Color.white;
        }
    }

    private void ShowDirectionChoice()
    {
        if (gameOverOverlay != null)
        {
            gameOverOverlay.color = new Color(0.08f, 0.08f, 0.08f, 0.72f);
        }

        infoLabel.color = Color.white;
        infoLabel.fontSize = 84f;
        infoLabel.text =
            "<size=110%><b>Vyber smer</b></size>\n\n" +
            "<color=#FFD966><b>1</b></color>   SK \u2192 EN\n" +
            "<color=#80CCFF><b>2</b></color>   EN \u2192 SK";
    }

    private TMP_FontAsset gameFont;

    private void ApplyGameFont(TextMeshProUGUI label)
    {
        if (label == null) return;
        if (gameFont == null)
        {
            // Try a retro/mono system font; fallback to default TMP font.
            string[] candidates = { "Consolas", "Courier New", "Lucida Console" };
            Font osFont = null;
            for (int i = 0; i < candidates.Length && osFont == null; i++)
            {
                osFont = Font.CreateDynamicFontFromOSFont(candidates[i], 48);
            }
            if (osFont != null)
            {
                gameFont = TMP_FontAsset.CreateFontAsset(osFont);
                if (gameFont != null)
                {
                    gameFont.name = "GameRuntimeFont";
                }
            }
        }

        if (gameFont != null)
        {
            label.font = gameFont;
        }

        label.fontStyle = FontStyles.Bold;
    }

    private void BuildUi()
    {
        var canvasGo = new GameObject("UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        wordLabel = CreateLabel(canvasGo.transform, "WordLabel", 64f, new Vector2(0.5f, 1f), new Vector2(0f, -80f), TextAlignmentOptions.Center);
        typedLabel = CreateLabel(canvasGo.transform, "TypedLabel", 64f, new Vector2(0.5f, 1f), new Vector2(0f, -170f), TextAlignmentOptions.Center);
        scoreLabel = CreateLabel(canvasGo.transform, "ScoreLabel", 40f, new Vector2(0f, 1f), new Vector2(40f, -40f), TextAlignmentOptions.TopLeft);
        scoreLabel.color = new Color(0.9f, 0.9f, 0.9f);
        levelLabel = CreateLabel(canvasGo.transform, "LevelLabel", 40f, new Vector2(1f, 1f), new Vector2(-40f, -40f), TextAlignmentOptions.TopRight);
        levelLabel.color = LevelColor;
        bestLabel = CreateLabel(canvasGo.transform, "BestLabel", 32f, new Vector2(1f, 1f), new Vector2(-40f, -95f), TextAlignmentOptions.TopRight);
        bestLabel.color = new Color(0.45f, 1f, 0.55f);
        directionLabel = CreateLabel(canvasGo.transform, "DirectionLabel", 32f, new Vector2(0f, 1f), new Vector2(40f, -95f), TextAlignmentOptions.TopLeft);
        directionLabel.color = new Color(0.75f, 0.75f, 0.75f);

        var overlayGo = new GameObject("GameOverOverlay", typeof(RectTransform), typeof(Image));
        overlayGo.transform.SetParent(canvasGo.transform, false);
        var overlayRect = (RectTransform)overlayGo.transform;
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;
        gameOverOverlay = overlayGo.GetComponent<Image>();
        gameOverOverlay.color = new Color(0f, 0f, 0f, 0f);
        gameOverOverlay.raycastTarget = false;

        infoLabel = CreateLabel(canvasGo.transform, "InfoLabel", 72f, new Vector2(0.5f, 0.5f), Vector2.zero, TextAlignmentOptions.Center);
    }

    private TextMeshProUGUI CreateLabel(Transform parent, string name, float size, Vector2 anchor, Vector2 offset, TextAlignmentOptions alignment)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        var rect = (RectTransform)go.transform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = offset;
        rect.sizeDelta = new Vector2(1400f, 120f);

        var text = go.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.alignment = alignment;
        ApplyGameFont(text);
        return text;
    }
}
