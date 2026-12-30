
namespace PrinceGame
{
    public abstract class Enumeration : AnimationEnumeration
    {
        public enum LevelName
        {
            dungeon_none = 0,
            dungeon_prison = 1,
            dungeon_cave = 2,
            dungeon_guards = 3,
            dungeon_skeleton = 4,
            palace_mirror = 5,
            palace_thief = 6,
            palace_plunge = 7,
            dungeon_weightless = 8,
            dungeon_mouse = 9,
            dungeon_twisty = 10,
            palace_quad = 11,
            palace_fragile = 12,
            dungeon_tower = 13,
            dungeon_jaffar = 14,
            palace_rescue = 15,
            dungeon_potions = 16
        }

        public enum SpriteType
        {
            nothing,
            kid,
            sultan,
            guard,
            skeleton,
            serpent,
            splash
        }

        public enum Input
        {
            left,
            right,
            down,
            up,
            upshift,
            leftshift,
            rightshift,
            shift,
            leftup,
            rightup,
            leftdown,
            righdown,
            none
        }

        public enum TileType
        {
            space = 0,
            floor = 1,
            spikes = 2,
            posts = 3,
            gate = 4,
            dpressplate = 5,
            //;down
            pressplate = 6,
            // ;up
            closeplate = 7,
            // ;w/floor  //AMF when loose shake?!?!!?!?
            pillarbottom = 8,
            pillartop = 9,
            flask = 10,
            loose = 11,
            panelwof = 12,
            // ;w/o floor
            mirror = 13,
            rubble = 14,
            upressplate = 15,
            exit = 16,
            //left door portion
            exit2 = 17,
            //right door portion
            slicer = 18,
            torch = 19,
            block = 20,
            bones = 21,
            sword = 22,
            window = 23,
            window2 = 24,
            archbot = 25,
            archtop1 = 26,
            archtop2 = 27,
            archtop3 = 28,
            archtop4 = 29,
            tile_torch_rubble = 30,
            gatefall = 31,
            lava = 32,
            chomper = 33,
            panel = 34,
            // panel over a gate, w/floor
            tile_loose = 43
        }

        public enum Items
        {
            nothing,
            sword,
            flask,
            flaskbig,
            potion,
            poison,
            feather,
            inverter
        }

        public enum StateTile
        {
            normal,
            // normal state
            close,
            //close animation
            closefast,
            //close fast animation
            closed,
            //close
            open,
            //opening animation
            opened,
            dpressplate,
            //;down
            pressplate,

            closeplate,

            dcloseplate,
            // ;up
            loose,
            //loose floor
            loosefall,
            //when loose fall
            rubble,
            //when floor break
            looseshake,
            //when loose shake but dont fall
            brick,
            //floor/space with brickwall
            mask,
            //mask state
            //,sword //sword tile now item!!
            bones,
            //bones

            kill,

            exit_close_left,
            exit_close_left_up,
            exit_close_right,
            exit_close_right_up,
            exit_open_left,
            exit_open_right,

            exit,

            exit2
        }

        public enum State
        {
            none,
            // my state
            question,
            //my state for interpretation
            crouch,
            //my state
            godown,
            //my state invert standup
            ready,
            //my state guard ready 
            startrun,
            stand,
            standjump,
            runjump,
            turn,
            runturn,
            stepfall,
            jumphangMed,
            hang,
            climbup,
            hangdrop,
            freefall,
            runstop,
            jumpup,
            fallhang,
            jumpbackhang,
            softland,
            jumpfall,
            stepfall2,
            medland,
            rjumpfall,
            hardland,
            hangfall,
            jumphangLong,
            hangstraight,
            rdiveroll,
            sdiveroll,
            highjump,
            step1,
            step2,
            step3,
            step4,
            step5,
            step6,
            step7,
            step8,
            step9,
            step10,
            step11,
            step12,
            step13,
            fullstep,
            turnrun,
            testfoot,
            bumpfall,
            hardbump,
            bump,
            superhijump,
            standup,
            stoop,
            impale,
            crush,
            deadfall,
            halve,
            //COMBAT ACTION
            engarde,
            advance,
            retreat,
            strike,
            flee,
            turnengarde,
            strikeblock,
            readyblock,
            landengarde,
            bumpengfwd,
            bumpengback,
            blocktostrike,
            strikeadv,
            climbdown,
            blockedstrike,
            climbstairs,
            dropdead,
            stepback,
            climbfail,
            stabbed,
            faststrike,
            strikeret,
            alertstand,
            drinkpotion,
            crawl,
            alertturn,
            fightfall,
            efightfall,
            efightfallfwd,
            running,
            stabkill,
            fastadvance,
            goalertstand,
            arise,
            turndraw,
            guardengarde,
            pickupsword,
            resheathe,
            fastsheathe,
            Pstand,
            Vstand,
            Vwalk,
            Vstop,
            Palert,
            Pback,
            Vexit,
            Mclimb,
            Vraise,
            Plie,
            patchfall,
            Mscurry,
            Mstop,
            Mleave,
            Pembrace,
            Pwaiting,
            Pstroke,
            Prise,
            Pcrouch,
            Pslump,
            Mraise,
            splash_player,
            // my state PoP.net 
            splash_enemy,
            // my state PoP.net
            delete,

            drinkpotionbig,

            burned
            //my state for delete and disrupt a object from memory
        }

    }
}
