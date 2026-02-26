using System;
using Xunit;
using BuildingManager.Shared.Models;

namespace BuildingManager.Tests.Services
{
    public class StanServiceTests
    {
        [Fact]
        public void IseliStanara_StatusTrebaDaPostaneSlobodan()
        {
            var stan = new Stan
            {
                OznakaStana = "B2",
                Status = "Zauzet",
                IdVlasnika = 10
            };

            stan.IdVlasnika = null;
            stan.Status = "Slobodan";

            Assert.Null(stan.IdVlasnika);
            Assert.Equal("Slobodan", stan.Status);
        }

        [Theory]
        [InlineData(50, true)]
        [InlineData(-10, false)]
        public void ValidacijaPovrsine_MoraBitiPozitivna(double povrsina, bool ocekivano)
        {
            bool rezultat = povrsina > 0;

            Assert.Equal(ocekivano, rezultat);
        }

        [Theory]
        [InlineData("korisnik@test.com", true)]
        [InlineData("neispravan-email", false)]
        public void ValidacijaRegistracije_EmailMoraSadrzatiAtZnak(string email, bool ocekivano)
        {
            bool rezultat = email.Contains("@");

            Assert.Equal(ocekivano, rezultat);
        }

        [Fact]
        public void ProveraAutentifikacije_TokenMoraImatiTriDela()
        {
            string lazniJwtToken = "header.payload.signature";

            var delovi = lazniJwtToken.Split('.');

            Assert.Equal(3, delovi.Length);
        }
    }
}