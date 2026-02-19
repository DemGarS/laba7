using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using laba7.DBCon;
using laba7.BuilderBurger;

    public class BurgerDirector
    { private readonly IBurgerBuilder _builder;
        public BurgerDirector(IBurgerBuilder builder)
        {
            _builder = builder;
        }
        public void BuildDefault()
        {
            _builder
            .AddCheese()
            .AddTomato()
            .AddPickles();

        } 
        public void BuildWithBacone()
        {
            _builder
                        .AddCheese()
            .AddTomato()
            .AddPickles();
        }
    }

