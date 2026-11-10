:root {
    --primary: #2457A7;
    --primary - dark: #16345D;
    --primary - light: #EAF1FC;
    --accent: #F4A340;
    --background: #F7F9FC;
    --text - dark: #202B3C;
    --text - muted: #718096;
    --white: #FFFFFF;
}

* {
    box- sizing: border - box;
}

body {
    font - family: 'Segoe UI', Arial, sans - serif;
    background: var(--background);
    color: var(--text - dark);
    margin: 0;
}

a {
    text - decoration: none;
}

.navbar {
    background: var(--white);
    padding: 15px 0;
    box - shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.navbar - brand {
    color: var(--primary)!important;
    font - size: 25px;
    font - weight: 750;
    letter - spacing: -0.7px;
}

.brand - icon {
    display: inline - flex;
    align - items: center;
    justify - content: center;
    background: var(--primary);
    color: white;
    width: 38px;
    height: 38px;
    border - radius: 10px;
    margin - right: 7px;
}

.nav - link {
    color: #526176;
    font - weight: 500;
    margin: 0 8px;
}

.nav - link: hover,
.nav - link.active {
    color: var(--primary);
}

.btn - primary - custom {
    background: var(--primary);
    color: white;
    border: 1px solid var(--primary);
    padding: 11px 24px;
    border - radius: 8px;
    font - weight: 600;
}

.btn - primary - custom:hover {
    background: var(--primary - dark);
    color: white;
    border - color: var(--primary - dark);
}

.btn - outline - custom {
    border: 1px solid var(--primary);
    color: var(--primary);
    padding: 11px 24px;
    border - radius: 8px;
    font - weight: 600;
}

.btn - outline - custom:hover {
    background: var(--primary);
    color: white;
}

.hero {
    background: linear - gradient(120deg, #16345D, #2457A7);
    color: white;
    padding: 85px 0;
    overflow: hidden;
}

.hero h1 {
    font - size: clamp(36px, 5vw, 54px);
    font - weight: 750;
    line - height: 1.15;
    margin - bottom: 20px;
}

.hero p {
    color: #DCE8F8;
    font - size: 17px;
    line - height: 1.8;
}

.hero - label {
    display: inline - block;
    background: rgba(255, 255, 255, 0.13);
    color: #FFFFFF;
    padding: 8px 15px;
    border - radius: 30px;
    font - size: 13px;
    margin - bottom: 20px;
}

.hero - visual {
    background: rgba(255, 255, 255, 0.10);
    border: 1px solid rgba(255, 255, 255, 0.18);
    border - radius: 25px;
    padding: 35px;
}

.hero - visual - icon {
    font - size: 100px;
    color: white;
}

.section - padding {
    padding: 70px 0;
}

.section - heading {
    font - size: 32px;
    font - weight: 750;
    color: var(--primary - dark);
}

.section - subtitle {
    color: var(--text - muted);
    max - width: 600px;
    margin: 12px auto 35px;
}

.feature - card,
.item - card {
    background: white;
    border: 1px solid #E9EDF4;
    border - radius: 14px;
    padding: 25px;
    height: 100 %;
    transition: 0.25s ease;
}

.feature - card: hover,
.item - card:hover {
    transform: translateY(-5px);
    box - shadow: 0 12px 30px rgba(31, 65, 112, 0.09);
}

.feature - icon {
    width: 52px;
    height: 52px;
    border - radius: 12px;
    background: var(--primary - light);
    color: var(--primary);
    display: flex;
    align - items: center;
    justify - content: center;
    font - size: 23px;
    margin - bottom: 20px;
}

.feature - card h5,
.item - card h5 {
    font - weight: 700;
    margin - bottom: 12px;
}

.feature - card p,
.item - card p {
    color: var(--text - muted);
    line - height: 1.7;
}

.item - image {
    background: var(--primary - light);
    height: 145px;
    border - radius: 10px;
    display: flex;
    align - items: center;
    justify - content: center;
    color: var(--primary);
    font - size: 55px;
    margin - bottom: 18px;
}

.status - badge {
    display: inline - block;
    padding: 5px 11px;
    border - radius: 20px;
    font - size: 12px;
    font - weight: 650;
    background: #E5F5EC;
    color: #25824A;
}

.cta - section {
    background: var(--primary - light);
    padding: 55px 20px;
    border - radius: 18px;
}

.site - footer {
    background: var(--primary - dark);
    color: white;
    padding: 45px 0 20px;
}

.site - footer p,
.site - footer a {
    color: #C8D5E7;
}

.site - footer a:hover {
    color: white;
}

.footer - bottom {
    border - top: 1px solid rgba(255, 255, 255, 0.15);
    padding - top: 20px;
    margin - top: 30px;
}


.auth - wrapper {
    min - height: calc(100vh - 75px);
    display: flex;
    align - items: center;
    justify - content: center;
    padding: 45px 15px;
    background: linear - gradient(135deg, #EDF3FC, #F8FAFD);
}

.auth - card {
    width: 100 %;
    max - width: 470px;
    background: white;
    padding: 38px;
    border - radius: 17px;
    box - shadow: 0 12px 40px rgba(24, 52, 93, 0.09);
}

.auth - heading {
    color: var(--primary - dark);
    font - weight: 750;
}

.form - label {
    font - weight: 600;
    color: #34445B;
}

.form - control,
.form - select {
    padding: 12px 14px;
    border: 1px solid #DCE3ED;
    border - radius: 8px;
}

.form - control: focus,
.form - select:focus {
    border - color: var(--primary);
    box - shadow: 0 0 0 3px rgba(36, 87, 167, 0.12);
}


.dashboard - welcome {
    background: linear - gradient(120deg, #16345D, #2457A7);
    color: white;
    padding: 38px;
    border - radius: 16px;
}

.dashboard - stat {
    background: white;
    border: 1px solid #E9EDF4;
    border - radius: 13px;
    padding: 22px;
    height: 100 %;
}

.dashboard - stat h3 {
    color: var(--primary);
    font - weight: 750;
}

.dashboard - action {
    display: block;
    background: white;
    border: 1px solid #E9EDF4;
    border - radius: 12px;
    padding: 22px;
    color: var(--text - dark);
    height: 100 %;
    transition: 0.2s;
}

.dashboard - action:hover {
    border - color: var(--primary);
    color: var(--primary);
    transform: translateY(-3px);
}

.dashboard - action i {
    font - size: 28px;
    color: var(--primary);
    display: block;
    margin - bottom: 12px;
}

@media(max - width: 768px) {
    .hero {
        padding: 55px 0;
    }

    .hero - visual {
        margin - top: 35px;
    }

    .section - padding {
        padding: 50px 0;
    }

    .auth - card {
        padding: 25px;
    }

    .dashboard - welcome {
        padding: 25px;
    }
}
