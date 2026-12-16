window.fitlifeAuth = {

    save: function (token, expiresAt, fullName, medlemId) {

        sessionStorage.setItem("fitlife_token", token);
        sessionStorage.setItem("fitlife_expires", expiresAt);
        sessionStorage.setItem("fitlife_name", fullName);
        sessionStorage.setItem("fitlife_medlemid", medlemId);
    },

    getToken: function () {

        const session = this.getSession();

        return session ? session.token : null;
    },

    getSession: function () {

        const token = sessionStorage.getItem("fitlife_token");
        const expiresAt = sessionStorage.getItem("fitlife_expires");

        if (!token || !expiresAt) {
            this.clear();
            return null;
        }

        const expiration = Date.parse(expiresAt);

        if (!Number.isFinite(expiration) || Date.now() >= expiration) {
            this.clear();
            return null;
        }

        return {
            token: token,
            expiresAt: expiresAt,
            fullName: sessionStorage.getItem("fitlife_name") || "",
            medlemId: sessionStorage.getItem("fitlife_medlemid") || ""
        };
    },

    clear: function () {

        sessionStorage.removeItem("fitlife_token");
        sessionStorage.removeItem("fitlife_expires");
        sessionStorage.removeItem("fitlife_name");
        sessionStorage.removeItem("fitlife_medlemid");
    }
};