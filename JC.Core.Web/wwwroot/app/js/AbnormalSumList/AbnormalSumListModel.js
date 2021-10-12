define(['app'], function (app) {

    //定义model，类似于Entity实体
    function Psersona(values) {
        values = values || {};
       this.id = values['id'] || app.utils.generateGUID();


        this.costomerName = values['costomerName'] || '';

    }

    return Psersona;
});