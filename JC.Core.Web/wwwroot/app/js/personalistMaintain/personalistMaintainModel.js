define(['app'], function (app) {

    //定义model，类似于Entity实体
    function PsersonaList(values) {
        values = values || {};
       this.id = values['id'] || app.utils.generateGUID();


        this.CarNum = values['CarNum'] || '';
		this.AbnormalType = values['AbnormalType'] || '';

    }

    return PsersonaList;
});